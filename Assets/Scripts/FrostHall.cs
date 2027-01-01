using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class FrostHall : MonoBehaviour
{
    internal const string Hint = "빙축열실 · 운반대에 올라 전력 셀을 연결하세요. 벽이나 얼음에 닿을 때까지 직진합니다.";
    public const int Size = 7, StartDock = 3, FirstDock = 21, SecondDock = 27, ExitDock = 45;
    public const int FirstStop = 20, SecondStop = 39;
    private const float FreezeTime = 2f;
    [SerializeField] private Transform raft, motor, firstSocket, secondSocket, firstIce, secondIce;
    [SerializeField] private GameObject front, back, left, right, firstLamp, secondLamp, shutter;
    private int position, target, phase;
    private float elapsed, duration, freeze;
    private WorkshopPlayer passenger;
    private Vector3 offset;
    private Transform poweredCooler;

    internal bool Sailing => passenger != null;
    internal bool Moving => position != target;
    internal bool Ready => phase == 2 && position == ExitDock && !Sailing;
    private string Goal => phase == 0 ? "1번 냉각기" : phase == 1 ? "2번 냉각기" : "출구 부두";
    private bool AtGoal => position == (phase == 0 ? FirstDock : phase == 1 ? SecondDock : ExitDock);

    // Indices run left to right, starting at the entrance row. The map and scene use the same layout.
    public static Vector3 Center(int index) => new Vector3((index % Size - 3) * 6, 4, 1167 + index / Size * 6);
    public static bool Blocked(int index, int phase) =>
        index is 2 or 16 or 28 or 48 or 24 or 44 or 36 or 26 ||
        (phase >= 1 && index == FirstStop) || (phase >= 2 && index == SecondStop);

    public static int Stop(int start, Vector2Int direction, int phase)
    {
        if (Mathf.Abs(direction.x) + Mathf.Abs(direction.y) != 1) return start;
        int col = start % Size, row = start / Size;
        while (true)
        {
            int x = col + direction.x, y = row + direction.y;
            if (x < 0 || y < 0 || x >= Size || y >= Size || Blocked(y * Size + x, phase))
                return row * Size + col;
            col = x;
            row = y;
        }
    }

    public void Restore(bool complete)
    {
        position = target = complete ? ExitDock : StartDock;
        phase = complete ? 2 : 0;
        passenger = null;
        poweredCooler = null;
        elapsed = duration = freeze = 0;
        raft.position = Center(position);
        SetIce(firstIce, complete ? 1 : 0);
        SetIce(secondIce, complete ? 1 : 0);
        Refresh();
    }

    private static void SetIce(Transform ice, float progress)
    {
        var p = ice.position;
        p.y = Mathf.SmoothStep(-1,4,progress);
        ice.position = p;
    }

    private void Refresh()
    {
        // Never open a gangway while passing a dock or while the deck is powered.
        back.SetActive(Sailing || position != StartDock);
        left.SetActive(Sailing || position != FirstDock);
        right.SetActive(Sailing || position != SecondDock);
        front.SetActive(!Ready);
        firstLamp.SetActive(phase >= 1);
        secondLamp.SetActive(phase >= 2);
        shutter.SetActive(!Ready);
    }

    internal (bool accepted, string message) Launch(Vector2Int direction)
    {
        if (!Sailing || Moving) return (false,"정차 후 방향을 선택하세요.");
        target = Stop(position,direction,phase);
        if (!Moving) return (false,"이쪽은 막혀 있습니다. 지도 기준으로 방향을 고르세요.");
        duration = .45f + Vector3.Distance(Center(position),Center(target)) / 9f;
        elapsed = 0;
        return (true,"");
    }

    internal void Tick(float dt)
    {
        if (Moving)
        {
            elapsed = Mathf.Min(elapsed + dt, duration);
            float t = Mathf.SmoothStep(0,1,elapsed / duration);
            raft.position = Vector3.Lerp(Center(position),Center(target),t);
            passenger.RideTo(raft.position + offset);
            if (elapsed >= duration) position = target;
        }
        if (freeze <= 0) return;
        freeze = Mathf.Max(0,freeze-dt);
        SetIce(phase == 0 ? firstIce : secondIce, 1 - freeze / FreezeTime);
        if (freeze == 0)
        {
            phase++;
            Refresh();
        }
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false,"운반대가 멈추면 회수할 수 있습니다.");
        if (freeze > 0) return (false,"결빙 중 · 셀 잠김");
        if (action == Action.FrostMotor)
        {
            if (Sailing)
            {
                passenger = null;
                cell.Attach(hand);
                Refresh();
                return (true,AtGoal ? Goal + "에 도착했습니다." : "셀 회수 완료 · 운반대에 다시 꽂으면 운항합니다.");
            }
            if (cell.transform.parent != hand) return (false,"냉각기에서 셀을 회수하세요.");
            offset = player.transform.position - raft.position;
            if (Mathf.Abs(offset.x) > 2.5f || Mathf.Abs(offset.z) > 2.5f || Mathf.Abs(offset.y) > .35f)
                return (false,"운반대 위에서 연결하세요.");
            passenger = player;
            cell.Attach(motor);
            Refresh();
            return (true,"");
        }

        bool first = action == Action.FrostFirst;
        if (Sailing || position != (first ? FirstDock : SecondDock))
            return (false,"부두에 정박한 뒤 셀을 회수하세요.");
        var socket = first ? firstSocket : secondSocket;
        if (poweredCooler == socket)
        {
            cell.Attach(hand);
            poweredCooler = null;
            return (true,"새 얼음이 운반대를 멈춰 줍니다. 다음 목적지 · " + Goal);
        }
        if (phase != (first ? 0 : 1) || cell.transform.parent != hand)
            return (false,"결빙 완료 · 다음 목적지 " + Goal);
        poweredCooler = socket;
        cell.Attach(socket);
        freeze = FreezeTime;
        return (true,"");
    }

    internal void DrawHud()
    {
        FrostMap.Draw(position, target, Moving ? Mathf.SmoothStep(0,1,elapsed/duration) : 0, phase, Sailing);
        string status = freeze > 0 ? "결빙 중 · " + Mathf.CeilToInt(freeze) + "초" :
            poweredCooler ? "결빙 완료 · E 셀 회수" :
            Moving ? "이동 중 · " + Goal :
            Sailing && AtGoal ? "정박 완료 · E 셀 회수" :
            Ready ? "출구 개방" : "목적지 · " + Goal;
        GUI.Box(new Rect(16, Screen.height - 48, 254, 32), status);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(back, left, right, front, shutter);
        room.Follow(raft);
    }
}
