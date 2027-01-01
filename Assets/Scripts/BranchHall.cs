using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class BranchHall : MonoBehaviour
{
    internal const string Hint = "냉각수 분기실 · 입구 펌프를 가동하세요. 물은 한 수조만 채울 수 있습니다.";
    private enum Pool { Empty, Entry, Filter, Return, Exit }
    [SerializeField] private Transform[] water, floats, sockets;
    [SerializeField] private GameObject[] barriers, pins;
    [SerializeField] private TextMesh display;
    private Pool filled, target, pinned;
    private int installed;
    private float progress;
    private bool Moving => filled != target;
    internal bool Ready => !Moving && filled == Pool.Exit && installed < 0;
    private static string Name(Pool p) => p switch {
        Pool.Entry => "입구", Pool.Filter => "여과", Pool.Return => "환수", Pool.Exit => "출구", _ => "없음"
    };
    internal string Status => Moving ? $"{Name(target)} 수조로 이송 중" :
        $"만수  {Name(filled)}  /  고정  {Name(pinned)}";

    public void Restore(bool complete)
    {
        filled = target = complete ? Pool.Exit : Pool.Empty;
        pinned = complete ? Pool.Return : Pool.Empty;
        installed = -1;
        progress = 0;
        Refresh();
    }

    internal void Tick(float dt)
    {
        if (!Moving) return;
        progress = Mathf.Min(1, progress + dt / 2f);
        if (progress >= 1) filled = target;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < floats.Length; i++)
        {
            Pool pool = (Pool)(i + 1);
            float level = Mathf.SmoothStep(filled == pool ? 1 : 0, target == pool ? 1 : 0, progress);
            water[i].position = new Vector3(water[i].position.x, .3f + 3 * level, water[i].position.z);
            floats[i].position = new Vector3(floats[i].position.x, pool == pinned ? 4 : 1 + 3 * level, floats[i].position.z);
            // Close both ends before motion and until the power cell is back in hand.
            barriers[i].SetActive(Moving || installed >= 0 || (pool != pinned && pool != filled));
        }
        pins[0].SetActive(pinned == Pool.Filter);
        pins[1].SetActive(pinned == Pool.Return);
        if (display.text != Status) display.text = Status;
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "이송 중 · 수위가 안정될 때까지 기다리세요.");
        int socket = action == Action.BranchPump ? 0 : action == Action.BranchFilter ? 1 :
            action == Action.BranchReturn ? 2 : -1;
        if (installed >= 0)
        {
            if (socket != installed) return (false, "가동한 소켓에서 전력 셀을 회수하세요.");
            cell.Attach(hand);
            installed = -1;
            Refresh();
            return (true, filled == Pool.Entry ? "입구 부교 상승 · 중앙으로 이동하세요." : "셀 회수 완료 · 돌아갈 길이 없으면 같은 소켓으로 물을 되돌리세요.");
        }
        if (cell.transform.parent != hand) return (false, "전력 셀 필요");
        if (action == Action.BranchPinFilter || action == Action.BranchPinReturn)
        {
            Pool next = action == Action.BranchPinFilter ? Pool.Filter : Pool.Return;
            if (filled != next) return (false, "물이 찬 수조의 부교만 고정할 수 있습니다.");
            pinned = pinned == next ? Pool.Empty : next;
            Refresh();
            return (true, pinned == Pool.Empty ? "고정 해제" : $"{Name(next)} 부교 고정 · 물을 빼도 높이를 유지합니다.");
        }
        if (action == Action.BranchValve)
        {
            if (filled != Pool.Entry) return (false, "입구 수조의 물을 이미 보냈습니다.");
            target = Pool.Filter;
        }
        else
        {
            if (socket == 0 && filled == Pool.Empty) target = Pool.Entry;
            else if (socket == 1 && (filled == Pool.Filter || filled == Pool.Return))
                target = filled == Pool.Filter ? Pool.Return : Pool.Filter;
            else if (socket == 2 && (filled == Pool.Return || filled == Pool.Exit))
                target = filled == Pool.Return ? Pool.Exit : Pool.Return;
            else return (false, "연결된 수조에 물이 없습니다.");
            installed = socket;
            cell.Attach(sockets[socket]);
        }
        progress = 0;
        Refresh();
        return (true, $"{Name(target)} 수조로 냉각수를 보냅니다.");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(barriers);
        room.Follow(floats);
    }
}
