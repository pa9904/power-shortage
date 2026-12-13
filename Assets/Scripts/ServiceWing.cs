using UnityEngine;

public sealed class ServiceWing : MonoBehaviour
{
    [SerializeField] private Transform socket;
    [SerializeField] private GameObject serviceDoor;
    [SerializeField] private Transform bridge;
    [SerializeField] private GameObject inputLamp;
    [SerializeField] private GameObject serviceLamp;
    [SerializeField] private GameObject bridgeLamp;
    [SerializeField] private GameObject relayLamp;
    [SerializeField] private GameObject catchLamp;

    private bool bridgeSelected;
    private bool relayArmed;
    private bool bridgeCaught;
    private bool bridgePowered;
    private float extension;

    internal bool Cleared => bridgeCaught && extension == 1;

    private void Update()
    {
        float target = bridgePowered || bridgeCaught ? 1 : 0;
        if (extension != target)
            SetExtension(Mathf.MoveTowards(extension, target, Time.deltaTime / 1.35f));
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action command, WorkshopCell cell, Transform hand)
    {
        switch (command)
        {
            case WorkshopDevice.Action.WingSocket:
                if (cell.transform.parent == socket)
                {
                    cell.Attach(hand);
                    RefreshPower(cell);
                    return (true, bridgeCaught ? "셀을 회수했습니다. 고정 장치가 교량을 지탱합니다." : "셀을 회수했습니다. 고정하지 않은 장치는 멈춥니다.");
                }
                if (cell.transform.parent != hand)
                    return (false, "전원 소켓에 셀을 가져오세요.");
                cell.Attach(socket);
                RefreshPower(cell);
                return (true, bridgeSelected ? "교량 회로를 선택했습니다." : "점검실에 전력이 들어왔습니다. 옆방을 확인하세요.");
            case WorkshopDevice.Action.WingRoute:
                if (cell.transform.parent != socket)
                    return (false, "전력을 전환하려면 먼저 셀을 꽂으세요.");
                bridgeSelected = !bridgeSelected;
                RefreshPower(cell);
                if (!bridgeSelected)
                    return (true, "점검실에 전력이 들어왔습니다. 옆방에서 릴레이를 찾으세요.");
                return (true, relayArmed ? "교량에 전력이 들어왔습니다. 셀을 빼기 전에 건너편에서 교량을 고정하세요."
                    : "교량 회로를 선택했습니다. 점검실의 릴레이가 아직 연결되지 않았습니다.");
            case WorkshopDevice.Action.WingRelay:
                if (serviceDoor.activeSelf || cell.transform.parent != socket)
                    return (false, "릴레이를 연결하려면 전력을 점검실로 돌리세요.");
                relayArmed = true;
                RefreshPower(cell);
                return (true, "릴레이를 연결했습니다. 전환기로 돌아가 교량을 선택하세요.");
            case WorkshopDevice.Action.WingCatch:
                if (extension != 1)
                    return (false, "교량이 완전히 펼쳐진 뒤 고정하세요.");
                bridgeCaught = true;
                RefreshPower(cell);
                return (true, "교량을 고정했습니다. 소켓에서 셀을 회수해 건너오세요.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(WorkshopCell cell, bool completed)
    {
        bridgeSelected = false;
        relayArmed = completed;
        bridgeCaught = completed;
        RefreshPower(cell);
        SetExtension(completed ? 1 : 0);
    }

    private void RefreshPower(WorkshopCell cell)
    {
        bool hasPower = cell.transform.parent == socket;
        bool servicePowered = hasPower && !bridgeSelected;
        bridgePowered = hasPower && bridgeSelected && relayArmed;
        serviceDoor.SetActive(!servicePowered);
        inputLamp.SetActive(hasPower);
        serviceLamp.SetActive(servicePowered);
        bridgeLamp.SetActive(bridgePowered);
        relayLamp.SetActive(relayArmed);
        catchLamp.SetActive(bridgeCaught);
    }

    private void SetExtension(float fraction)
    {
        extension = fraction;
        bridge.localScale = new Vector3(1, 1, Mathf.Lerp(.04f, 1, extension));
    }
}
