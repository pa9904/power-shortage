using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class StarterCableHall : MonoBehaviour
{
    internal const string Hint = "발전기에 기동 케이블을 연결하고 전력 셀을 챙기세요.";
    private static readonly string[] Stations = { "하층 릴", "중계대", "기동대", "발전기" };
    private static readonly int[] Length = { 0, 12, 24, 30 };
    [SerializeField] private Transform[] sockets, lines, rollers, gates, gauge, coils;
    [SerializeField] private Transform plug, drum, fan, shutter, lamp;

    private int socket, tip;
    private readonly bool[] raised = new bool[2];
    private enum Motion { Idle, Feed, Guide }
    private Motion motion;
    private int lane;
    private float elapsed, duration;
    private int Free => 30 - Length[tip] - (raised[0] ? 6 : 0) - (raised[1] ? 6 : 0);
    internal bool Moving => motion != Motion.Idle;
    internal bool Done => tip == 3 && !Moving;
    internal string Status => $"케이블 끝 · {Stations[tip]}    잔량 {Free} / 30 m\n" +
        (Moving ? (motion == Motion.Feed ? "플러그 이송 중" : "롤러 이동 중") :
        (socket < 0 ? "셀 소지 중" : $"셀 장착 · {Stations[socket]}") + (Done ? "    발전기 가동" : ""));

    internal void Restore()
    {
        socket = -1;
        tip = 0;
        raised[0] = raised[1] = false;
        motion = Motion.Idle;
        fan.localRotation = Quaternion.identity;
        Draw(0);
    }

    private string Block(Action action, int tile)
    {
        if (Moving) return "장치가 멈출 때까지 기다리세요.";
        int station = action == Action.CableGuide ? tile / 2 : tile;
        if (socket >= 0 && socket != station) return Stations[socket] + "에서 셀을 회수하세요.";
        if (action == Action.CableSocket) return null;
        if (socket < 0) return "이 조작대에 셀을 장착하세요.";
        if (action == Action.CableFeed)
        {
            if (tip != station) return tip > station ? "이미 보낸 구간입니다." : "플러그가 " + Stations[tip] + "에 있습니다.";
            if (Length[tip+1] - Length[tip] > Free) return $"필요 6 m · 남은 길이 {Free} m";
        }
        else
        {
            int i = tile % 2;
            if (tip <= i) return "이 통로에 케이블이 없습니다.";
            if (!raised[i] && Free < 6) return $"필요 6 m · 남은 길이 {Free} m";
        }
        return null;
    }

    internal string Prompt(WorkshopDevice device)
    {
        var action = device.Command;
        int tile = device.Tile;
        if (action == Action.CableExit) return socket < 0 ? device.Label : "기동대에서 셀 회수";
        var reason = Block(action,tile);
        if (reason != null) return reason;
        if (action == Action.CableSocket) return socket < 0 ? "셀 장착 · " + Stations[tile] : "셀 회수";
        if (action == Action.CableFeed) return $"{Stations[tip+1]}로 보내기 · {Length[tip+1]-Length[tip]} m";
        return (tile%2 == 0 ? "하층" : "상층") + (raised[tile%2] ? " 내리기 · 6 m 회수" : " 올리기 · 6 m 사용");
    }

    internal (bool accepted,string message) Use(Action action,int tile,WorkshopCell cell,Transform hand)
    {
        var reason = Block(action,tile);
        if (reason != null) return (false,reason);
        if (action == Action.CableSocket)
        {
            socket = socket < 0 ? tile : -1;
            cell.Attach(socket < 0 ? hand : sockets[tile]);
            return (true, socket >= 0 ? Stations[tile]+" 연결 · 조작기를 선택하세요." :
                Done ? "발전기 가동 · 출구로 가세요." : "셀 회수 · 케이블은 현재 위치에 고정됩니다.");
        }
        motion = action == Action.CableFeed ? Motion.Feed : Motion.Guide;
        lane = tile%2;
        duration = motion == Motion.Guide ? 1.5f : (tip == 2 ? 1.8f : 3);
        elapsed = 0;
        Draw(0);
        return (true, motion == Motion.Guide ? (raised[lane] ? "통로 차단 · 6 m를 되감습니다." : "통로 개방 · 6 m를 사용합니다.") :
            tip == 2 ? "발전기 연결 · 셀을 챙겨 출구로 가세요." : Stations[tip+1]+"로 송출 · 낮은 케이블이 통로를 막습니다.");
    }

    internal void Tick(float dt)
    {
        if (Done) fan.Rotate(Vector3.forward,dt*125);
        if (!Moving) return;
        elapsed += dt;
        if (elapsed >= duration)
        {
            if (motion == Motion.Feed) tip++;
            else raised[lane] = !raised[lane];
            motion = Motion.Idle;
            Draw(0);
        }
        else Draw(Mathf.SmoothStep(0,1,elapsed/duration));
    }

    // Each arch adds two vertical lengths. Only the plug advances along the base rail.
    private void Draw(float progress)
    {
        bool feeding = motion == Motion.Feed;
        float distance = Length[tip] + (feeding ? progress * (Length[tip+1]-Length[tip]) : 0);
        float used = distance;
        Vector3 head = new Vector3(0,1,0);
        int index=0;
        void Wire(Vector3 end)
        {
            var part = lines[index++];
            Vector3 delta=end-head;
            part.gameObject.SetActive(delta.magnitude>.001f);
            if (delta.magnitude>.001f)
            {
                part.localPosition=(end+head)*.5f;
                part.localRotation=Quaternion.LookRotation(delta, Mathf.Abs(delta.y)>.001f ? Vector3.right : Vector3.up);
                part.localScale=new Vector3(.14f,.14f,delta.magnitude+.03f);
            }
            head=end;
        }
        for(int i=0;i<2;i++)
        {
            bool adjusting=motion==Motion.Guide && i==lane;
            float height=3*(raised[i] ? 1 : 0);
            if (adjusting) height=raised[i] ? 3*(1-progress) : 3*progress;
            used+=2*height;
            gates[i].gameObject.SetActive(adjusting || (feeding && tip==i) || (tip>i && !raised[i]));
            rollers[i].localPosition=Vector3.up*height;
            float x=Mathf.Clamp(distance-12*i,0,8);
            Wire(head+Vector3.right*Mathf.Min(2,x));
            Wire(head+Vector3.up*height);
            Wire(head+Vector3.right*Mathf.Clamp(x-2,0,4));
            Wire(head-Vector3.up*height);
            Wire(head+Vector3.right*Mathf.Max(0,x-6));
            Wire(head+(i==0?Vector3.up:Vector3.back)*Mathf.Clamp(distance-12*i-8,0,4));
        }
        Wire(head+Vector3.right*Mathf.Max(0,distance-24));
        plug.localPosition=head;
        drum.localRotation=Quaternion.Euler(0,0,-used*55);
        for(int i=0;i<5;i++)
        {
            bool wound=30-used>6*i+.01f;
            gauge[i].gameObject.SetActive(wound);
            coils[i].gameObject.SetActive(wound);
        }
        shutter.gameObject.SetActive(!Done);
        lamp.gameObject.SetActive(Done);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutter.gameObject);
        room.Follow(plug, drum, fan);
        foreach (var gate in gates) room.Gate(gate.gameObject);
    }
}
