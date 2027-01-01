using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class PurificationHall : MonoBehaviour
{
    internal const string Hint = "냉각수 정화실 · 주 펌프에 셀을 꽂고 역세척에 쓸 물을 준비하세요.";
    [SerializeField] private Transform pump, manifold, dirtyWater, cleanWater, dirtyDeck, cleanDeck;
    [SerializeField] private GameObject dirtyGates, cleanGates, exitGate, washLight, supplyLight;
    [SerializeField] private TextMesh front, rear, goal, route;
    private const int RawCapacity = 7, CleanCapacity = 4;
    private int raw, clean, nextRaw, nextClean;
    private bool washed, supply, processing;
    private float elapsed, duration, oldOffset;
    private Transform installed;
    internal bool Ready { get; private set; }
    private int Balance => supply ? 2 : 3;
    private bool Moving => elapsed < duration;
    internal string Goal => Ready ? "공급 완료 · 입구 쪽 출구로" :
        washed ? "본공급 목표   오염 2   정화 4" : "역세척 목표   오염 3   정화 4";
    internal string Status => Moving ? $"이송 중 → 오염 {nextRaw}   정화 {nextClean}" :
        $"오염 {raw}/7    정화 {clean}/4    {(supply ? "본공급" : "역세척")}";

    public void Restore(bool complete)
    {
        installed = null;
        washed = supply = Ready = complete;
        processing = false;
        raw = nextRaw = complete ? 2 : 0;
        clean = nextClean = 0;
        elapsed = duration = 0;
        oldOffset = Balance;
        Refresh();
    }

    private void StartFlow(int toRaw, int toClean, bool changeRoute = false)
    {
        nextRaw = toRaw;
        nextClean = toClean;
        oldOffset = Balance;
        if (changeRoute) supply = !supply;
        elapsed = 0;
        duration = 1f + .2f * Mathf.Max(Mathf.Abs(raw-toRaw), Mathf.Abs(clean-toClean));
        Refresh();
    }

    internal void Tick(float dt)
    {
        if (!Moving) return;
        elapsed = Mathf.Min(duration, elapsed + dt);
        if (!Moving)
        {
            raw = nextRaw;
            clean = nextClean;
            if (processing)
            {
                if (supply) Ready = true;
                else washed = true;
                processing = false;
            }
        }
        Refresh();
    }

    private static void Height(Transform obj, float y)
    {
        var p = obj.position;
        obj.position = new Vector3(p.x, y, p.z);
    }

    private void Refresh()
    {
        float t = Moving ? Mathf.SmoothStep(0,1,elapsed/duration) : 1;
        float r = Mathf.Lerp(raw,nextRaw,t), c = Mathf.Lerp(clean,nextClean,t);
        float balance = Mathf.Lerp(oldOffset,Balance,t);
        Height(dirtyWater, .2f + .45f*r);
        Height(cleanWater, .2f + .72f*c);
        Height(dirtyDeck, 4 + .8f*(r-balance));
        Height(cleanDeck, 4 + .8f*(c-CleanCapacity));
        bool locked = Moving || installed != null;
        dirtyGates.SetActive(locked || raw != Balance);
        cleanGates.SetActive(locked || clean != CleanCapacity);
        exitGate.SetActive(!Ready || locked);
        washLight.SetActive(washed);
        supplyLight.SetActive(Ready);
        front.text = rear.text = Status;
        goal.text = Goal;
        route.text = supply ? "본공급 · 복귀교 2칸" : "역세척 · 복귀교 3칸";
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "수위 조정 중 · 전력 셀 잠김");
        if (installed != null && ((action == Action.PurePump && installed == pump) ||
                                  (action == Action.PureProcess && installed == manifold)))
        {
            installed = null;
            cell.Attach(hand);
            Refresh();
            return (true, Ready ? "복귀교를 건너 입구 오른쪽 출구로 가세요." :
                "셀 회수 · 높이가 맞는 다리의 난간이 열립니다.");
        }
        if (Ready) return (false, "냉각수 공급 완료");
        if (action == Action.PurePump)
        {
            if (cell.transform.parent != hand) return (false, "전력 셀을 회수하세요.");
            installed = pump;
            cell.Attach(pump);
            Refresh();
            return (true, "급수는 오염수조를 채우고, 여과는 오염수가 떨어지거나 정화수조가 찰 때 멈춥니다.");
        }
        if (action == Action.PureRoute)
        {
            if (!washed) return (false, "필터 역세척 후 본공급으로 전환할 수 있습니다.");
            if (installed != null) return (false, "먼저 셀을 회수하세요.");
            StartFlow(raw,clean,true);
            return (true, $"복귀교 기준 {Balance}칸 · 같은 밸브로 되돌릴 수 있습니다.");
        }
        if (action == Action.PureProcess)
        {
            if (cell.transform.parent != hand) return (false, "전력 셀이 필요합니다.");
            if (washed && !supply) return (false, "역세척 완료 · 본공급 배관을 선택하세요.");
            if (raw != Balance || clean != CleanCapacity) return (false, Goal);
            installed = manifold;
            cell.Attach(manifold);
            processing = true;
            StartFlow(raw,0);
            return (true, supply ? "정화수 4칸을 냉각동에 공급합니다." : "정화수 4칸으로 필터를 역세척합니다.");
        }
        if (installed != pump) return (false, "주 펌프에 전력 셀을 연결하세요.");
        switch (action)
        {
            case Action.PureFill:
                if (raw == RawCapacity) return (false, "오염수조가 가득 찼습니다.");
                StartFlow(RawCapacity,clean);
                return (true, "오염수조 급수 중");
            case Action.PureFilter:
                int amount = Mathf.Min(raw,CleanCapacity-clean);
                if (amount == 0) return (false, raw == 0 ? "오염수조가 비었습니다." : "정화수조가 가득 찼습니다.");
                StartFlow(raw-amount,clean+amount);
                return (true, $"{amount}칸 여과 중");
            case Action.PureDrain:
                if (clean == 0) return (false, "정화수조가 비었습니다.");
                StartFlow(raw,0);
                return (true, "정화수조 전량 배수 중");
            default: return (false, "");
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(dirtyGates, cleanGates, exitGate);
        room.Follow(dirtyDeck, cleanDeck);
    }
}
