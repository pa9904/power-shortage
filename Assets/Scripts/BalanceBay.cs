using UnityEngine;

public sealed class BalanceBay : MonoBehaviour
{
    [SerializeField] private Transform[] weights;
    [SerializeField] private Transform span;
    [SerializeField] private GameObject entry;
    [SerializeField] private GameObject shortcut;
    [SerializeField] private GameObject southStop;
    [SerializeField] private GameObject northStop;
    [SerializeField] private TextMesh southDisplay;
    [SerializeField] private TextMesh northDisplay;

    // Each bit is set when its weight is on the west rack.
    private const int Initial = 0b0101; // 1 + 3
    internal const int Complete = 0b0110; // 2 + 3
    private int west;
    private int moving = -1;
    private bool powered;
    private bool raised;
    internal int WestMask => west;
    internal bool Balanced { get; private set; }

    internal void Restore(bool completed, int recorded)
    {
        moving = -1;
        west = completed ? (recorded == 0b1001 ? recorded : Complete) : Initial;
        for (int i = 0; i < weights.Length; i++)
            weights[i].position = Destination(i);
        Power(false);
        span.localPosition = raised ? Vector3.zero : Vector3.down * 2.6f;
        UpdateStops();
    }

    internal void Power(bool on)
    {
        powered = on;
        Refresh();
    }

    internal (bool, string) Shift(int index)
    {
        if (Balanced) return (false, "양쪽 5톤으로 고정됐습니다. 화물 정비장으로 돌아가세요.");
        if (!powered) return (false, "셀을 장착한 화물대를 중앙에 정차시키세요.");
        if (moving >= 0) return (false, "추가 멈춘 뒤 조작하세요.");
        moving = index;
        west ^= 1 << index;
        return (true, $"{index + 1}톤 추 이동 중. 서쪽이 무거우면 다리가 올라오고 양쪽이 5톤이면 고정됩니다.");
    }

    private Vector3 Destination(int i)
    {
        var p = weights[i].position;
        p.x = (west & (1 << i)) != 0 ? 12 : 17;
        return p;
    }

    private void Update()
    {
        var destination = raised ? Vector3.zero : Vector3.down * 2.6f;
        if (span.localPosition != destination)
        {
            span.localPosition = Vector3.MoveTowards(span.localPosition, destination, 3.2f * Time.deltaTime);
            UpdateStops();
        }
        if (moving < 0) return;
        var weight = weights[moving];
        var end = Destination(moving);
        weight.position = Vector3.MoveTowards(weight.position, end, 6 * Time.deltaTime);
        if (weight.position != end) return;
        moving = -1;
        Refresh();
    }

    private void UpdateStops()
    {
        bool closed = !raised || span.localPosition != Vector3.zero;
        southStop.SetActive(closed);
        northStop.SetActive(closed);
    }

    private void Refresh()
    {
        int load = 0;
        for (int i = 0; i < weights.Length; i++)
            if ((west & (1 << i)) != 0) load += i + 1;
        Balanced = load == 5;
        entry.SetActive(!powered && !Balanced);
        shortcut.SetActive(!Balanced);
        raised = Balanced || (powered && load > 5);
        UpdateStops();
        southDisplay.text = northDisplay.text = Balanced ? "5 : 5   고정" : $"서 {load}t   동 {10-load}t";
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entry, shortcut, southStop, northStop);
        room.FollowDeck(span);
        room.Follow(weights);
    }
}
