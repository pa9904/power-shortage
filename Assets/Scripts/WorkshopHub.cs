using UnityEngine;

public sealed class WorkshopHub : MonoBehaviour
{
    [SerializeField] private Transform mount;
    [SerializeField] private GameObject bridge;
    [SerializeField] private GameObject barriers;
    [SerializeField] private GameObject shortcut;
    [SerializeField] private GameObject relayLamp;
    [SerializeField] private GameObject lockLamp;
    [SerializeField] private GameObject freightScreen;

    private bool diverted;
    private bool returnOpen;
    internal bool Powered { get; private set; }
    internal bool Diverted => diverted;
    internal bool ReturnOpen => returnOpen;
    internal Transform Bridge => bridge.transform;
    internal event System.Action<bool> StateApplied;
    internal bool Secured { get; private set; }

    private FacilityMotion span, passage, shutter;

    internal void InstallMotion(FacilityAudio audio)
    {
        span = new FacilityMotion(audio, bridge, Vector3.right*10, barriers.transform);
        passage = new FacilityMotion(audio, shortcut);
        shutter = new FacilityMotion(audio, freightScreen);
    }

    internal void TickMotion(float dt)
    {
        span.Tick(dt);
        passage.Tick(dt);
        shutter.Tick(dt);
    }

    internal void Restore(bool completed)
    {
        diverted = returnOpen = Secured = completed;
        Apply(false, restoring: true);
    }

    internal (bool, string) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        bool powered = cell.transform.parent == mount;
        switch (action)
        {
            case WorkshopDevice.Action.HubFeed:
                if (powered)
                {
                    cell.Attach(hand);
                    Apply(false);
                    if (Secured)
                        return (true, "셀을 회수했습니다. 중앙 정비동에서 화물 검사실 단말을 사용하세요.");
                    return (true, diverted ? "화물문이 다시 닫혔습니다. 전원을 연결한 채 중앙에서 문을 고정하세요." :
                        "상층 다리가 접혔습니다. 서쪽 소켓에 셀을 꽂으면 다시 펼쳐집니다.");
                }
                if (cell.transform.parent != hand || Secured)
                    return (false, Secured ? "셀을 들고 중앙 정비동으로 가세요." : "서쪽 소켓에 꽂을 셀이 필요합니다.");
                cell.Attach(mount);
                Apply(true);
                return (true, diverted ? "화물문에 전력이 들어왔습니다. 중앙 고정 레버를 확인하세요." :
                    "상층 다리가 펼쳐졌습니다. 서쪽 경사로 위에서 동쪽 제어실로 건너가세요.");
            case WorkshopDevice.Action.HubRoute:
                if (!powered || Secured)
                    return (false, Secured ? "화물문이 고정됐습니다." : "서쪽 전력실에 셀이 필요합니다.");
                diverted = !diverted;
                Apply(true);
                return (true, diverted ? "화물문에 전력을 보냈습니다. 동쪽 경사로 아래에서 복귀 통로를 여세요." :
                    "상층 다리에 전력을 돌려보냈습니다. 화물문 전력이 끊겼습니다.");
            case WorkshopDevice.Action.HubReturn:
                if (returnOpen)
                    return (false, "중앙 복귀 통로가 이미 열려 있습니다.");
                returnOpen = true;
                Apply(powered);
                return (true, diverted ? "복귀 통로 개방. 전력을 끊기 전에 중앙에서 화물문을 고정하세요." :
                    "중앙 복귀 통로를 열었습니다. 상층에서 화물문으로 전력을 돌릴 수 있습니다.");
            case WorkshopDevice.Action.HubLock:
                if (Secured)
                    return (false, "화물문이 고정됐습니다. 서쪽 소켓에서 셀을 회수하세요.");
                if (!powered || !diverted)
                    return (false, "서쪽 전력실에서 전원을 공급하고 동쪽 상층에서 화물문으로 전환하세요.");
                Secured = true;
                Apply(true);
                return (true, "화물문 고정 완료. 서쪽 전력실에서 셀을 회수하세요.");
            default: return (false, string.Empty);
        }
    }

    private void Apply(bool powered, bool restoring = false)
    {
        Powered = powered;
        span.Set(powered && !diverted, restoring);
        passage.Set(!returnOpen, restoring);
        relayLamp.SetActive(powered && diverted);
        lockLamp.SetActive(Secured);
        shutter.Set(!Secured && !(powered && diverted), restoring);
        StateApplied?.Invoke(restoring);
    }
}
