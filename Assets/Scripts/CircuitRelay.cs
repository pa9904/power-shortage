using UnityEngine;

public sealed class CircuitRelay : MonoBehaviour
{
    [SerializeField] private GameObject entrance;
    [SerializeField] private GameObject bridge;
    [SerializeField] private GameObject[] lines;
    [SerializeField] private TextMesh reference;
    [SerializeField] private TextMesh target;
    [SerializeField] private TextMesh current;

    private int expected;
    private int active;
    private bool powered;
    internal bool Matched => active == expected;

    internal void SetReference(int mask) => expected = mask;

    internal void Restore(bool completed)
    {
        active = completed ? expected : 0b0011;
    }

    internal void Power(bool measured, bool eastPower)
    {
        powered = measured && eastPower;
        entrance.SetActive(!powered && !Matched);
        reference.text = measured ? "서쪽 " + Pair(expected) : "기준 미측정";
        target.text = measured ? "목표 " + Pair(expected) : "기준 미측정";
        Refresh();
    }

    internal (bool, string) Swap(int index)
    {
        if (Matched) return (false, "배선이 고정됐습니다. 동쪽 부하 시험기로 가세요.");
        if (!powered) return (false, "서쪽 기준을 기록하고 동쪽에 전력을 공급하세요.");
        int pair = 3 << index;
        int selected = active & pair;
        if (selected == 0 || selected == pair)
            return (false, "두 회선의 상태가 같습니다. 켜진 회선과 꺼진 회선을 교환하세요.");
        active ^= pair;
        Refresh();
        return (true, Matched ? "기준과 일치합니다. 다리를 건너 동쪽 부하를 시험하세요." :
            $"현재 {Pair(active)}   목표 {Pair(expected)}   켜진 회선 번호까지 맞춰야 합니다.");
    }

    private void Refresh()
    {
        bridge.SetActive(Matched);
        current.text = (Matched ? "고정 " : "현재 ") + Pair(active);
        for (int i = 0; i < lines.Length; i++)
            lines[i].SetActive((powered || Matched) && (active & (1 << i)) != 0);
    }

    private static string Pair(int mask)
    {
        int first = 0;
        for (int i = 1; i <= 4; i++)
        {
            if ((mask & (1 << (i - 1))) == 0) continue;
            if (first != 0) return $"{first} + {i}";
            first = i;
        }
        return "-";
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entrance);
        room.Deck(bridge);
    }
}
