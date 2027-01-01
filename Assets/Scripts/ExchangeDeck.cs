using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class ExchangeDeck : MonoBehaviour
{
    // Positive tiles move right, negative tiles move left. Zero is the gap.
    private readonly int[] slots = new int[7];
    private readonly Stack<int> history = new();
    [SerializeField] private Transform[] tiles;
    [SerializeField] private GameObject barriers;
    [SerializeField] private GameObject center;
    [SerializeField] private TextMesh status;
    [SerializeField] private GameObject handrail;
    private int gap;
    private bool moving;
    internal bool Locked { get; private set; }
    internal static bool Handles(Action action) => action >= Action.DeckBlueStep && action <= Action.DeckGoldStep;

    private Transform Tile(int id) => tiles[id > 0 ? id - 1 : 2 - id];
    private Vector3 Slot(int index) => transform.position + Vector3.right * (2 * (index - 3));

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        history.Clear();
        moving = false;
        gap = 3;
        slots[gap] = 0;
        for (int i = 0; i < 3; i++)
        {
            slots[i] = (complete ? -1 : 1) * (i + 1);
            slots[i + 4] = -slots[i];
            Tile(slots[i]).position = Slot(i);
            Tile(slots[i + 4]).position = Slot(i + 4);
        }
        Refresh();
    }

    private bool CanMove(int step)
    {
        int from = gap - step;
        int dir = step > 0 ? 1 : -1;
        if (from < 0 || from >= slots.Length || slots[from] * dir <= 0) return false;
        return Mathf.Abs(step) == 1 || slots[from + dir] * dir < 0;
    }

    internal (bool, string) Use(Action action)
    {
        if (Locked) return (false, "다리가 고정됐습니다. 서쪽 끝에서 위층 다리를 건너세요.");
        if (moving) return (false, "발판이 멈출 때까지 기다리세요.");

        int from;
        if (action == Action.DeckUndo)
        {
            if (history.Count == 0) return (false, "되돌릴 이동이 없습니다.");
            from = history.Pop();
        }
        else
        {
            int step = action switch
            {
                Action.DeckBlueStep => 1,
                Action.DeckBlueJump => 2,
                Action.DeckGoldStep => -1,
                Action.DeckGoldJump => -2,
                _ => 0
            };
            if (step == 0 || !CanMove(step))
                return (false, "빈칸으로만 이동합니다. 두 칸 이동은 다른 색 한 개를 넘을 때만 가능합니다.");
            from = gap - step;
            history.Push(gap);
        }
        int to = gap;
        slots[to] = slots[from];
        slots[from] = 0;
        gap = from;
        StartCoroutine(Slide(from, to));
        if (Sorted) return (true, "정렬 완료. 조작대 왼쪽으로 돌아서 다리를 건넌 후 출고하세요.");
        if (Stalled) return (true, "더 움직일 수 없습니다. 가운데 버튼으로 한 수씩 되돌리세요.");
        return (true, "파랑은 오른쪽, 노랑은 왼쪽으로 이동합니다. 가운데 버튼으로 한 수씩 되돌릴 수 있습니다.");
    }

    private bool Sorted => gap == 3 && slots[0] < 0 && slots[1] < 0 && slots[2] < 0;
    private bool Stalled => !CanMove(1) && !CanMove(-1) && !CanMove(2) && !CanMove(-2);

    private IEnumerator Slide(int from, int to)
    {
        moving = true;
        var tile = Tile(slots[to]);
        bool jump = Mathf.Abs(from - to) == 2;
        float duration = jump ? .62f : .35f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            float slide = jump ? Mathf.InverseLerp(.22f, .78f, t) : t;
            float height = jump ? Mathf.SmoothStep(0, .85f, Mathf.Min(t, 1 - t) / .22f) : 0;
            tile.position = Vector3.Lerp(Slot(from), Slot(to), Mathf.SmoothStep(0, 1, slide))
                + Vector3.up * height;
            yield return null;
        }
        tile.position = Slot(to);
        moving = false;
        Refresh();
    }

    private void Refresh()
    {
        Locked = Sorted;
        barriers.SetActive(!Locked);
        center.SetActive(Locked);
        handrail.SetActive(Locked);
        status.text = Locked ? "다리 고정 · 왼쪽에서 건너세요" :
            Stalled ? "이동 불가 · 한 수 되돌리기" : "노랑 3개   |   빈칸   |   파랑 3개";
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(barriers);
        room.Deck(center);
        room.Follow(tiles);
    }
}
