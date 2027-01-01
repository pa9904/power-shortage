using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class ShippingHydraulics : MonoBehaviour
{
    public const float TrackHeight = 3.8f;
    [SerializeField] private Transform[] water;
    [SerializeField] private Transform[] spans;
    [SerializeField] private TextMesh[] gauges;
    [SerializeField] private GameObject[] lights;
    [SerializeField] private TextMesh status;
    private readonly int[] capacity = { 8, 5, 3 };
    private readonly int[] volume = new int[3];
    private int source;
    internal bool Moving { get; private set; }
    internal bool Aligned => !Moving && volume[0] == 4 && volume[1] == 4;
    internal static bool Handles(Action action) => action >= Action.TankA && action <= Action.TankReset;

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        Moving = false;
        source = -1;
        volume[0] = completed ? 4 : 8;
        volume[1] = completed ? 4 : 0;
        volume[2] = 0;
        Refresh();
    }

    internal (bool, string) Use(Action action)
    {
        if (Aligned)
            return (false, "선로가 고정됐습니다. 왼쪽 출하 버튼을 누르세요.");
        if (action == Action.TankReset)
        {
            Restore(false);
            return (true, "수조만 초기화했습니다. 출하 검사는 유지됩니다.");
        }
        int tank = action - Action.TankA;
        if (source == tank)
        {
            source = -1;
            Refresh();
            return (true, "선택을 취소했습니다.");
        }
        if (source < 0)
        {
            if (volume[tank] == 0)
                return (false, "빈 수조입니다. 물을 보낼 수조부터 고르세요.");
            source = tank;
            Refresh();
            return (true, "받을 수조를 고르세요. 같은 버튼을 누르면 취소합니다.");
        }
        int amount = Mathf.Min(volume[source], capacity[tank] - volume[tank]);
        if (amount == 0)
            return (false, "가득 찬 수조입니다. 다른 수조를 고르세요.");
        StartCoroutine(Transfer(source, tank, amount));
        return (true, volume[0] == 4 && volume[1] == 4
            ? "선로 정렬 완료. 왼쪽 출하 버튼을 누르세요." : $"{amount} L 이송합니다.");
    }

    private IEnumerator Transfer(int from, int to, int amount)
    {
        Moving = true;
        source = -1;
        volume[from] -= amount;
        volume[to] += amount;
        Refresh();
        for (float t = 0; t < 1; t += Time.deltaTime / .75f)
        {
            Draw(from, volume[from] + amount * (1 - t));
            Draw(to, volume[to] - amount * (1 - t));
            yield return null;
        }
        Moving = false;
        Refresh();
    }

    private void Refresh()
    {
        status.text = Moving ? "펌프 가동 중  ·  1 kW" : Aligned ? "선로 고정  ·  왼쪽에서 출하" :
            source < 0 ? "보낼 수조 → 받을 수조  |  비거나 가득 차면 정지" :
            $"{(char)('A' + source)}에서 보낼 곳 선택  ·  같은 버튼으로 취소";
        for (int i = 0; i < 3; i++)
        {
            lights[i].SetActive(source == i);
            gauges[i].text = $"{(char)('A' + i)}   {volume[i]} / {capacity[i]} L   목표 {(i == 2 ? 0 : 4)}";
            Draw(i, volume[i]);
        }
    }

    private void Draw(int i, float litres)
    {
        float height = Mathf.Max(.01f, litres * .36f);
        Transform fill = water[i];
        fill.localScale = new Vector3(1.8f, height, .8f);
        fill.position = new Vector3(fill.position.x, TrackHeight + .2f + height / 2, fill.position.z);
        if (i < spans.Length)
        {
            Transform rail = spans[i];
            rail.position = new Vector3(0, TrackHeight - .40f + (litres - 4) * .45f, rail.position.z);
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Follow(spans);
    }
}
