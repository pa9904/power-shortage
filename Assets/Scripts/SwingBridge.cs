using UnityEngine;

public sealed class SwingBridge : MonoBehaviour
{
    [SerializeField] private Transform pivot;
    [SerializeField] private GameObject entry;
    [SerializeField] private GameObject shortcut;
    [SerializeField] private GameObject cable;
    [SerializeField] private GameObject southGate;
    [SerializeField] private GameObject eastGate;
    [SerializeField] private GameObject islandSouth;
    [SerializeField] private GameObject islandEast;
    private const float East = 0, South = 90;
    private float angle;
    private float target;
    private bool powered;
    internal bool Connected { get; private set; }

    internal void Restore(bool completed)
    {
        Connected = completed;
        target = angle = East;
        pivot.localRotation = Quaternion.identity;
        Supply(false);
    }

    internal void Supply(bool on)
    {
        powered = on;
        entry.SetActive(!powered || Connected);
        shortcut.SetActive(!Connected);
        cable.SetActive(Connected);
        UpdateGates();
    }

    private void Update()
    {
        if (angle == target || !powered) return;
        angle = Mathf.MoveTowards(angle, target, Time.deltaTime * 60f);
        pivot.localRotation = Quaternion.Euler(0, angle, 0);
        if (angle == target) UpdateGates();
    }

    private void UpdateGates()
    {
        bool moving = angle != target;
        southGate.SetActive(moving || angle != South);
        eastGate.SetActive(moving || angle != East);
        islandSouth.SetActive(southGate.activeSelf);
        islandEast.SetActive(eastGate.activeSelf);
    }

    internal (bool, string) Use(WorkshopDevice.Action command)
    {
        if (Connected)
            return (false, "회전교는 동쪽에 고정됐습니다. 배선실 전환기에서 교량을 선택하세요.");
        if (!powered)
            return (false, "배선실 점검 회로와 릴레이를 확인하세요.");
        if (angle != target)
            return (false, "회전교가 멈출 때까지 기다리세요.");
        if (command == WorkshopDevice.Action.SwingConnect)
        {
            if (angle != East)
                return (false, "동쪽 배선실의 노란 접점에 다리를 맞춰야 합니다.");
            Connected = true;
            Supply(powered);
            return (true, "동쪽 접점 연결 완료. 회전교를 건너 배선실에서 교량 회로를 선택하세요.");
        }
        if (command == WorkshopDevice.Action.SwingCall && angle == South)
            return (false, "다리가 도착했습니다. 섬에서 다리 방향을 바꿀 수 있습니다.");
        target = angle == East ? South : East;
        UpdateGates();
        return (true, target == South ? "회전교가 남쪽 승강장 쪽으로 돌아옵니다." : "동쪽으로 회전합니다. 섬에서 접점을 연결하면 다리가 고정됩니다.");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entry, shortcut, southGate, eastGate, islandSouth, islandEast);
        room.FollowDeck(pivot);
    }
}
