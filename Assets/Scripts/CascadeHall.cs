using System;
using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class CascadeHall : MonoBehaviour
{
    internal const string Hint = "1번 파란 펌프에 셀을 꽂으세요. 냉매가 흐르는 구간에만 얼음다리가 생깁니다.";

    // Station numbers match the signs. Zero means no second outlet or no outlet.
    private static readonly (int main, int alternate)[] outlets =
    {
        (2,5), (6,1), (2,4), (8,0),
        (6,0), (10,7), (8,3), (12,0),
        (13,0), (11,9), (15,7), (16,11),
        (14,0), (10,15), (16,0), (0,0)
    };

    public static bool Switchable(int node) => outlets[node].alternate != 0;
    public static int Next(int node, int mask) =>
        ((mask & (1 << node)) == 0 ? outlets[node].main : outlets[node].alternate) - 1;

    public static int[] Trace(int mask, int phase)
    {
        var path = new List<int>(16);
        int node = phase == 0 ? 0 : 3;
        int outlet = phase == 0 ? 3 : 15;
        // Stop before a repeated station. The whole path back to the pump stays open.
        while (node >= 0 && !path.Contains(node))
        {
            path.Add(node);
            if (node == outlet) break;
            node = Next(node, mask);
        }
        return path.ToArray();
    }

    public static bool CanSend(int[] path, int phase)
    {
        if (path.Length == 0) return false;
        int tail = path[path.Length-1];
        return phase == 0 ? tail == 3 :
            phase == 1 && tail == 15 && Array.IndexOf(path,0) >= 0 && Array.IndexOf(path,12) >= 0;
    }

    public static Vector3 Center(int node) =>
        new Vector3(-21 + 14*(node%4), 4 + 2*(node/4), 1338 + 14*(node/4));
    public static int From(int edge) => edge < 12 ? 4*(edge/3) + edge%3 : edge-12;
    public static int To(int edge) => From(edge) + (edge < 12 ? 1 : 4);

    [SerializeField] private Transform[] spans, arrows;
    [SerializeField] private GameObject[] fences, lights;
    [SerializeField] private GameObject shutter;
    [SerializeField] private Transform carriage, inlet, booster, receiver;
    private int mask, phase;
    private int[] route = Array.Empty<int>();
    private int[] pending;
    private bool sending, recovered;
    private float elapsed;
    private const float Freeze = 1.15f, Hop = .42f;
    internal bool Busy => sending || pending != null;
    internal bool Ready => recovered;
    private int Target => phase == 0 ? 3 : 15;

    public void Restore(bool complete)
    {
        phase = complete ? 2 : 0;
        mask = 0;
        sending = false;
        recovered = complete;
        route = Array.Empty<int>();
        pending = null;
        elapsed = 0;
        carriage.position = inlet.position;
        Refresh();
    }

    private static bool Flows(int[] path, int edge)
    {
        int a = From(edge), b = To(edge);
        int i = Array.IndexOf(path,a);
        return i >= 0 && ((i > 0 && path[i-1] == b) || (i+1 < path.Length && path[i+1] == b));
    }

    private void Span(int edge, float height)
    {
        var span = spans[edge];
        span.gameObject.SetActive(height > 0);
        var mid = (Center(From(edge)) + Center(To(edge))) * .5f;
        span.position = mid - Vector3.up * (1-height) * 3;
    }

    private void Refresh()
    {
        shutter.SetActive(!Ready);
        for (int i=0; i<arrows.Length; i++)
        {
            lights[i].SetActive(Array.IndexOf(route,i) >= 0);
            int next = Next(i,mask);
            bool show = next >= 0 && i != Target;
            arrows[i].gameObject.SetActive(show);
            if (show)
            {
                var direction = Center(next) - Center(i);
                direction.y = 0;
                arrows[i].rotation = Quaternion.LookRotation(direction);
            }
        }
        for (int i=0; i<spans.Length; i++)
        {
            bool open = Flows(route,i);
            Span(i,open ? 1 : 0);
            fences[i].SetActive(!open || sending || (pending != null && !Flows(pending,i)));
        }
    }

    private void Reroute()
    {
        pending = Trace(mask,phase);
        elapsed = 0;
        Refresh();
    }

    // The cell stays on one carriage through both deliveries. Its location drives the map.
    private Vector3 Stop(int index)
    {
        if (index == 0) return phase == 0 ? inlet.position : booster.position;
        if (index == route.Length-1) return phase == 0 ? booster.position : receiver.position;
        return Center(route[index]) + Vector3.up * 1.15f;
    }

    internal void Tick(float dt)
    {
        if (!Busy) return;
        elapsed += dt;
        if (sending)
        {
            int i = Mathf.Min((int)(elapsed/Hop), route.Length-2);
            float t = Mathf.Clamp01(elapsed/Hop-i);
            carriage.position = Vector3.Lerp(Stop(i),Stop(i+1),t) + Vector3.up*(2*t*(1-t));
            if (elapsed < Hop*(route.Length-1)) return;
            carriage.position = Stop(route.Length-1);
            sending = false;
            phase++;
            route = Array.Empty<int>();
            if (phase == 1) Reroute();
            else Refresh();
            return;
        }

        for (int i=0; i<spans.Length; i++)
            Span(i,Mathf.SmoothStep(Flows(route,i) ? 1 : 0, Flows(pending,i) ? 1 : 0, elapsed/Freeze));
        if (elapsed < Freeze) return;
        route = pending;
        pending = null;
        Refresh();
    }

    internal (bool accepted, string message) Use(Action action, int node, WorkshopPlayer player,
        WorkshopCell cell, Transform hand)
    {
        if (Busy) return (false,"이송 중에는 장치가 잠깁니다.");
        var delta = player.transform.position - Center(node);
        if (Mathf.Abs(delta.x)>3.55f || Mathf.Abs(delta.z)>3.55f)
            return (false,"발판 안쪽에서 조작하세요.");

        if (action == Action.CascadePump)
        {
            if (phase != 0) return (false,"4번 펌프가 공급 중입니다.");
            if (route.Length > 0)
            {
                cell.Attach(hand);
                route = Array.Empty<int>();
                Refresh();
                return (true,"셀 회수 · 밸브 방향은 유지됩니다.");
            }
            if (cell.transform.parent != hand) return (false,"전력 셀이 필요합니다.");
            cell.Attach(carriage);
            Reroute();
            return (true,"초록 밸브로 냉매의 방향을 바꾸세요. 4번 수신기에서 셀을 부를 수 있습니다.");
        }
        if (action == Action.CascadeValve)
        {
            if (!Switchable(node) || Array.IndexOf(route,node) < 0)
                return (false,"냉매가 도착한 발판에서만 전환할 수 있습니다.");
            mask ^= 1 << node;
            Reroute();
            return (true,$"{node+1}번 밸브 · {Next(node,mask)+1}번으로 공급 방향 변경");
        }
        if (phase == 2 && node == 15 && !recovered)
        {
            cell.Attach(hand);
            recovered = true;
            Refresh();
            return (true,"냉각동 정상 가동 · 셀을 들고 출구로 가세요.");
        }
        if (node != Target || phase == 2)
            return (false,phase == 0 ? "4번 수신기에서 먼저 셀을 부르세요." : "이송이 끝났습니다.");
        if (!CanSend(route,phase)) return (false,"1번과 13번을 모두 거쳐야 합니다. 지나온 길의 밸브를 바꾸세요.");
        sending = true;
        elapsed = 0;
        Refresh();
        return (true,phase == 0 ? "4번 펌프로 셀 이송 · 기존 통로가 닫히고 공급 방향이 바뀝니다." :
            "두 냉각기 가동 · 16번 수신기에 도착한 셀을 회수하세요.");
    }

    internal string Prompt(WorkshopDevice device)
    {
        if (Busy) return sending ? "셀 이송 중" : "결빙 중";
        int n = device.Tile;
        switch (device.Command)
        {
            case Action.CascadePump:
                return phase != 0 ? "4번에서 공급 중" : route.Length == 0 ? "1번 펌프에 셀 연결" : "공급 중단 · 셀 회수";
            case Action.CascadeValve:
                return Array.IndexOf(route,n)<0 ? "냉매 공급 필요" :
                    $"{n+1}번 밸브 · {Next(n,mask ^ (1<<n))+1}번으로 전환";
            case Action.CascadeReceive:
                if (phase == 2) return Ready ? "회수 완료" : "셀 회수";
                if (n != Target) return phase == 0 ? "먼저 4번에 공급" : "4번 펌프 가동 중";
                return CanSend(route,phase) ? $"{n+1}번으로 셀 호출" : "1·13번 냉각기 연결 필요";
            case Action.CascadeExit:
                return Ready ? "냉각동 완료 · 기록 저장" : "16번에서 셀 회수 필요";
            default: return device.Label;
        }
    }

    private string Status()
    {
        if (sending) return $"{Target+1}번으로 셀 이송 중 · {Mathf.CeilToInt((route.Length-1)*Hop-elapsed)}초 남음";
        if (pending != null) return "냉매 경로 변경 중";
        if (phase == 2) return Ready ? "출구 단말에서 E로 냉각동 완료" : "16번 수신기에서 셀 회수";
        if (route.Length == 0) return "1번 파란 펌프에 전력 셀 연결";
        if (CanSend(route,phase)) return $"{Target+1}번 수신기에서 셀 호출";
        int last = route[route.Length-1];
        if (phase == 1 && last == 15)
            return Array.IndexOf(route,0)<0
                ? (Array.IndexOf(route,12)<0 ? "1번과 13번 냉각기를 거치세요." : "1번 냉각기를 거치세요.")
                : "13번 냉각기를 거치세요.";
        return Next(last,mask) < 0 ? $"냉매 종점 {last+1}번 · 앞쪽 밸브를 바꾸세요." :
            $"{last+1}번에서 순환 중단 · 밸브 방향을 바꾸세요.";
    }

    internal void DrawHud(WorkshopPlayer player)
    {
        var p = player.transform.position - Center(0);
        int here = Mathf.Clamp(Mathf.RoundToInt(p.x/14),0,3) + 4*Mathf.Clamp(Mathf.RoundToInt(p.z/14),0,3);
        var aim = player.TargetDevice();
        int[] preview = null;
        if (!Busy && aim && aim.Command == Action.CascadeValve && Array.IndexOf(route,aim.Tile)>=0)
            preview = Trace(mask ^ (1<<aim.Tile),phase);
        int cellNode = sending ? route[Mathf.Min(Mathf.FloorToInt(elapsed/Hop),route.Length-1)] :
            phase == 2 ? (Ready ? -1 : 15) : phase == 1 ? 3 : (route.Length > 0 || pending != null ? 0 : -1);
        CascadeMap.Draw(pending ?? route,preview,mask,phase,here,cellNode,Status());
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutter);
        room.Gate(fences);
        room.Follow(carriage);
        room.Follow(spans);
    }
}
