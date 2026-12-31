using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class SortingCrane : MonoBehaviour
{
    // Crate index also encodes size, from smallest to largest.
    [SerializeField] private Transform[] crates;
    [SerializeField] private Transform[] pads;
    [SerializeField] private GameObject[] indicators;
    [SerializeField] private Transform hook;
    [SerializeField] private Transform cable;
    [SerializeField] private TextMesh status;
    private readonly Stack<int>[] stacks = { new(), new(), new() };
    private static readonly string[] Names = { "서쪽", "임시", "동쪽" };
    private int selected = -1;
    private const float Spacing = .66f;
    public event Action Balanced;
    internal bool Ready => stacks[2].Count == crates.Length;
    internal Transform Hook => hook;
    internal bool Moving { get; private set; }

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        Moving = false;
        foreach (var stack in stacks) stack.Clear();
        int start = complete ? 2 : 0;
        for (int i = crates.Length - 1; i >= 0; i--)
        {
            crates[i].position = NextSlot(start);
            stacks[start].Push(i);
        }
        hook.position = Above(0);
        CancelSelection();
    }

    internal void CancelSelection()
    {
        selected = -1;
        foreach (var light in indicators) light.SetActive(false);
        status.text = Ready ? "동쪽 다리 고정" : "동쪽에 화물 3개 쌓기";
    }

    internal (bool, string) Select(int pad)
    {
        if (Moving) return (false, "화물을 옮기는 중입니다.");
        if (Ready) return (false, "동쪽 다리가 고정됐습니다. 아래층에서 셀을 동쪽으로 보내세요.");
        if (selected == pad)
        {
            CancelSelection();
            return (true, "선택을 취소했습니다.");
        }
        if (selected < 0)
        {
            if (stacks[pad].Count == 0) return (false, "빈 적재대입니다. 옮길 화물을 먼저 고르세요.");
            selected = pad;
            indicators[pad].SetActive(true);
            status.text = Names[pad] + " → 어디로?";
            return (true, "내려놓을 곳을 고르세요. 같은 버튼은 선택 취소입니다.");
        }
        int crate = stacks[selected].Peek();
        if (stacks[pad].Count > 0 && stacks[pad].Peek() < crate)
            return (false, "큰 화물은 작은 화물 위에 놓을 수 없습니다. 다른 곳을 고르세요.");
        StartCoroutine(Transfer(selected, pad, crate));
        return (true, pad == 2 && stacks[pad].Count == crates.Length - 1
            ? "마지막 화물이 도착하면 동쪽 다리가 고정됩니다. 입구에서 셀을 반송한 뒤 동쪽으로 보내세요."
            : "화물을 내려놓은 뒤 다음 출발지를 고르세요.");
    }

    private Vector3 NextSlot(int pad) => pads[pad].position + Vector3.up * (Spacing * stacks[pad].Count);
    private Vector3 Above(int pad) => pads[pad].position + Vector3.up * 3.45f;

    private IEnumerator Transfer(int from, int to, int crate)
    {
        Moving = true;
        status.text = Names[from] + " → " + Names[to];
        var cargo = crates[crate];
        var offset = Vector3.up * .43f;
        yield return Travel(Above(from));
        yield return Travel(cargo.position + offset);
        yield return Travel(Above(from), cargo);
        yield return Travel(Above(to), cargo);
        yield return Travel(NextSlot(to) + offset, cargo);
        stacks[from].Pop();
        stacks[to].Push(crate);
        yield return Travel(Above(to));
        Moving = false;
        CancelSelection();
        if (Ready) Balanced?.Invoke();
    }

    private void LateUpdate()
    {
        float railHeight = Above(0).y + .4f;
        float length = railHeight - hook.position.y;
        cable.position = hook.position + Vector3.up * (length * .5f);
        cable.localScale = new Vector3(.09f, length, .09f);
    }

    private IEnumerator Travel(Vector3 destination, Transform cargo = null)
    {
        while (hook.position != destination)
        {
            hook.position = Vector3.MoveTowards(hook.position, destination, 13f * Time.deltaTime);
            if (cargo != null) cargo.position = hook.position - Vector3.up * .43f;
            yield return null;
        }
    }
}
