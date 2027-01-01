using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class MagneticDock : MonoBehaviour
{
    internal const string Hint = "자력 하역실 · 입구 전자석에 셀을 꽂아 왼쪽 화물대를 불러오세요.";
    public const float Height = CounterweightHall.High;
    public static Vector3 Berth(int i) => i switch
    {
        0 => new Vector3(0, Height, 469),
        1 => new Vector3(7, Height, 476),
        2 => new Vector3(0, Height, 483),
        _ => new Vector3(-7, Height, 476)
    };

    [SerializeField] private Transform platform, hoist, trolley, sender, receiver, hatchFront, hatchBack;
    [SerializeField] private Transform[] sockets;
    [SerializeField] private GameObject[] fences;
    [SerializeField] private GameObject stop, readyLamp, shutter;
    [SerializeField] private TextMesh display;
    private int berth;
    private bool busy, suspended, released, inTransit, hatchPowered;
    internal bool Recovered { get; private set; }

    public static Vector3 RailPoint(Vector3 point) => new Vector3(point.x, Height + 6.4f, point.z);

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        busy = suspended = inTransit = hatchPowered = false;
        Recovered = released = completed;
        berth = completed ? 2 : 3;
        platform.position = Berth(berth);
        hoist.position = RailPoint(platform.position);
        trolley.position = completed ? receiver.position : sender.position;
        Refresh();
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (busy) return (false, "이송이 끝나면 조작하세요.");
        if (Recovered) return (false, "셀을 들고 화물 압축실로 가세요.");
        Transform holder = cell.transform.parent;
        if (action >= Action.MagnetEntry && action <= Action.MagnetExit)
        {
            int target = action - Action.MagnetEntry;
            if (suspended && holder == sockets[target])
            {
                cell.Attach(hand);
                StartCoroutine(Lower());
                return (true, "전자석 해제. 화물대가 내려오면 직접 건너세요.");
            }
            // Keep the player clear of the moving deck and its closing guards.
            Vector3 p = player.transform.position;
            if (target != 0 && (Mathf.Abs(p.x) > 3.45f || Mathf.Abs(p.z - 476) > 3.45f))
                return (false, "중앙 바닥에 완전히 올라선 뒤 전자석을 켜세요.");
            if (target == 2 && !released)
                return (false, "정비로를 건너 상층 반송기에 셀을 꽂아 출구 선로를 여세요.");
            if (holder != hand)
                return (false, inTransit ? "중앙 수신기에서 셀을 회수하세요." : "사용 중인 소켓에서 셀을 회수하세요.");
            if (berth == target) return (false, "이미 화물대가 놓여 있습니다.");
            cell.Attach(sockets[target]);
            StartCoroutine(Transfer(target));
            return (true, "화물대가 도착하면 같은 소켓에서 셀을 빼세요.");
        }

        switch (action)
        {
            case Action.MagnetSend:
                if (released) return (false, "출구 선로가 열렸습니다. 중앙으로 돌아가세요.");
                if (berth != 1 || holder != hand) return (false, "셀을 들고 정비로를 건너세요.");
                cell.Attach(trolley);
                inTransit = true;
                StartCoroutine(ReturnCell());
                return (true, "반송 중. 화물대를 건너 중앙 수신기에서 셀을 받으세요.");
            case Action.MagnetReceive:
                if (!inTransit || holder != trolley) return (false, "정비로 위 반송기에서 셀을 보내세요.");
                cell.Attach(hand);
                inTransit = false;
                Refresh();
                return (true, "출구 선로 개방 완료. 출구 전자석으로 화물대를 옮기세요.");
            case Action.HatchFeed:
                if (holder != hand || berth != 2) return (false, "셔터를 통과해 안쪽 소켓에서 셀을 받으세요.");
                cell.Attach(hatchFront);
                StartCoroutine(PassCell(cell));
                return (true, "셔터 개방. 통과한 뒤 뒤를 돌아 셀을 회수하세요.");
            case Action.HatchTake:
                if (!hatchPowered || holder != hatchBack || player.transform.position.z < 493.2f)
                    return (false, "셔터를 완전히 통과한 뒤 셀을 회수하세요.");
                cell.Attach(hand);
                hatchPowered = false;
                Recovered = true;
                Refresh();
                return (true, "셀 회수 완료. 화물 압축실로 이동하세요.");
            default:
                return (false, "");
        }
    }

    private IEnumerator Transfer(int target)
    {
        busy = suspended = true;
        Refresh();
        Vector3 hub = new Vector3(0, Height, 476);
        Vector3 lift = Vector3.up * 4.8f;
        yield return Move(platform, Berth(berth) + lift, 1.1f);
        yield return Move(platform, hub + lift, 1.05f);
        yield return Move(platform, Berth(target) + lift, 1.05f);
        berth = target;
        busy = false;
        Refresh();
    }

    private IEnumerator Lower()
    {
        busy = true;
        yield return Move(platform, Berth(berth), 1.1f);
        suspended = busy = false;
        Refresh();
    }

    private IEnumerator ReturnCell()
    {
        busy = true;
        yield return Move(trolley, receiver.position, 3);
        released = true;
        busy = false;
        Refresh();
    }

    private IEnumerator PassCell(WorkshopCell cell)
    {
        busy = true;
        yield return Move(cell.transform, hatchBack.position, .65f);
        cell.Attach(hatchBack);
        hatchPowered = true;
        busy = false;
        Refresh();
    }

    private IEnumerator Move(Transform item, Vector3 end, float seconds)
    {
        Vector3 start = item.position;
        for (float t = 0; t < 1; t += Time.deltaTime / seconds)
        {
            item.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0, 1, t));
            if (item == platform) hoist.position = RailPoint(item.position);
            yield return null;
        }
        item.position = end;
        if (item == platform) hoist.position = RailPoint(end);
    }

    private void Refresh()
    {
        for (int i = 0; i < fences.Length; i++) fences[i].SetActive(suspended || berth != i);
        stop.SetActive(!released);
        readyLamp.SetActive(released);
        shutter.SetActive(!hatchPowered);
        display.text = suspended ? (busy ? "화물대 이동 중" : "셀 회수 → 화물대 하강") :
            !released ? "정비로 → 상층 반송기" : inTransit ? "중앙 수신기 · 셀 회수" : "출구 선로 개방";
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(stop, shutter);
        room.Gate(fences);
        room.Follow(platform, hoist, trolley);
    }
}
