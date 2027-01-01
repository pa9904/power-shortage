using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class DualFeedHall : MonoBehaviour
{
    internal const string Hint = "투입대에 셀을 장착하세요. 주황색은 통전, 청록색 점선은 보행로입니다.";
    [SerializeField] private Transform cart, mount, lever;
    [SerializeField] private GameObject entryLock, exitLock, relayOn, relayOff, lowerOn, slopeOn;
    private static readonly string[] Names = { "투입대", "중계대", "인양대", "출구 데크" };
    private int dock, target;
    private float elapsed;
    private bool loaded, lower;

    public static Vector3 Station(int i) => i == 3 ? new Vector3(32,6,18) : Vector3.right * (16*i);
    internal bool Moving => dock != target;
    internal bool Ready => dock == 3 && !loaded;
    private bool Live(int segment) => segment == 0 || (segment == 1 ? lower : !lower);
    private static string Effect(int to) => to == 1 ? " · 출구교 열림" : " · 입구교 열림";

    internal void Restore()
    {
        loaded = lower = false;
        dock = target = 0;
        Refresh();
    }

    private void Refresh()
    {
        cart.localPosition = Station(dock);
        entryLock.SetActive(!loaded && dock == 0);
        exitLock.SetActive(Ready);
        relayOn.SetActive(dock == 1);
        relayOff.SetActive(dock != 1);
        lowerOn.SetActive(lower);
        slopeOn.SetActive(!lower);
        lever.localRotation = Quaternion.Euler(0,0,lower ? 38 : -38);
    }

    // Two controls per span. Even IDs are the near end, odd IDs the far end.
    private string RailOrder(int tile, out int to)
    {
        int segment = tile / 2, here = segment + tile % 2;
        int other = segment + 1 - tile % 2;
        to = dock;
        if (!loaded) return "전력 셀 장착 필요";
        if (!Live(segment)) return "보행 중 · 출구 데크에서 전원 전환";
        if (dock != here && dock != other) return "이 구간 양쪽에 운반대가 없습니다.";
        to = dock == here ? other : here;
        return (to == here ? Names[dock]+"에서 부르기" : Names[to]+"로 보내기")
            + (segment < 2 ? Effect(to) : "");
    }

    internal string Prompt(WorkshopDevice d)
    {
        if (Moving) return "셀 운반 중";
        if (d.Command == Action.FeedRail) return RailOrder(d.Tile, out _);
        if (d.Command == Action.FeedLever) return lower ? "경사 통전 · 경사로 닫힘" : "하부 통전 · 경사로 열림";
        if (d.Command == Action.FeedPort) return dock != d.Tile ? "운반대 대기" : loaded ? "셀 회수" : Ready ? "회수 완료" : "셀 장착";
        return d.Label;
    }

    internal (bool, string) Use(Action action, int tile, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Moving || Ready) return (false, Ready ? "오른쪽 출구로 이동하세요." : "운반 중");
        int here = action == Action.FeedLever ? 3 : action == Action.FeedPort ? tile : tile/2 + tile%2;
        Vector3 offset = transform.InverseTransformPoint(player.transform.position) - Station(here);
        if (Mathf.Abs(offset.x)>2.25f || Mathf.Abs(offset.z)>2.25f || Mathf.Abs(offset.y)>.25f)
            return (false, "발판 안쪽에서 조작하세요.");
        if (action == Action.FeedPort)
        {
            if (dock != here || cell.transform.parent != (loaded ? mount : hand)) return (false, "운반대가 도착해야 합니다.");
            loaded = !loaded;
            cell.Attach(loaded ? mount : hand);
            Refresh();
            return (true, Ready ? "셀 회수 완료 · 오른쪽 출구로 이동하세요." :
                loaded ? "입구 경사로 개방 · 통전 레일 양쪽에서 셀을 보내거나 부를 수 있습니다." : Hint);
        }
        if (!loaded) return (false, Hint);
        if (action == Action.FeedLever)
        {
            lower = !lower;
            Refresh();
            return (true, lower ? "하부 통전 · 경사 레일을 걸어서 내려갈 수 있습니다." : "경사 통전 · 하부 레일 보행 가능");
        }
        string order = RailOrder(tile, out target);
        elapsed = 0;
        return (Moving, order);
    }

    internal void Tick(float dt, FacilityAudio audio = null)
    {
        if (!Moving) return;
        elapsed += dt;
        float t = Mathf.Clamp01(elapsed / 2.2f);
        Vector3 position = Vector3.Lerp(Station(dock), Station(target), Mathf.SmoothStep(0,1,t));
        if (dock == 3 || target == 3)
            position.y = Mathf.InverseLerp(2.4f,15.6f,position.z) * 6;
        cart.localPosition = position;
        if (t < 1) return;
        dock = target;
        Refresh();
        audio?.OpenDoor();
    }

    internal string Status => $"셀  {(Moving ? Names[target]+" 이동 중" : loaded ? Names[dock] : "소지")}    |    {(dock == 1 ? "출구교" : "입구교")} 개방    |    {(lower ? "하부" : "경사")} 레일 통전";

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entryLock, exitLock, relayOn, relayOff, lowerOn, slopeOn);
        room.Follow(cart, lever);
    }
}
