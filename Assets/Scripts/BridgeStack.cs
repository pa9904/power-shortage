using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class BridgeStack : MonoBehaviour
{
    public const float Height = 4.2f;
    [SerializeField] private Transform[] plates;
    [SerializeField] private GameObject[] lamps;
    [SerializeField] private GameObject upGate, downGate, barrier;
    [SerializeField] private TextMesh status, route;

    // Index 0 is the smallest plate. The first plate on a rack is always on top.
    private readonly int[] rack = new int[4];
    private readonly Stack<(int plate, int origin)> history = new();
    private int selected;
    private bool allEast;
    internal bool Built { get; private set; }

    internal void Restore(bool completed)
    {
        history.Clear();
        selected = -1;
        Built = completed;
        System.Array.Fill(rack, completed ? 2 : 0);
        Refresh();
    }

    internal void UpdateRoute(bool authorized, bool aligned)
    {
        upGate.SetActive(!authorized);
        allEast = aligned;
        route.text = aligned ? "하층 전부 동쪽 · 입구로 복귀" : "하층 2 + 3 전환 · 동쪽으로 연결";
    }

    internal (bool, string) Use(Action action)
    {
        if (Built)
            return (false, "상층 다리는 이미 고정됐습니다.");
        if (action == Action.StackUndo)
        {
            selected = -1;
            if (!history.TryPop(out var last))
            {
                Refresh();
                return (false, "되돌릴 이동이 없습니다.");
            }
            rack[last.plate] = last.origin;
            Refresh();
            return (true, "마지막 교량판 이동을 되돌렸습니다.");
        }

        int destination = action - Action.StackWest;
        int top = System.Array.IndexOf(rack, destination);
        if (selected < 0)
        {
            if (top < 0)
                return (false, "빈 받침입니다. 옮길 교량판부터 선택하세요.");
            selected = destination;
            Refresh();
            return (true, "받침을 선택하세요. 같은 버튼은 선택 취소입니다.");
        }
        if (selected == destination)
        {
            selected = -1;
            Refresh();
            return (true, "선택을 취소했습니다.");
        }
        int plate = System.Array.IndexOf(rack, selected);
        if (top >= 0 && plate > top)
            return (false, "작은 판 위에는 큰 판을 놓을 수 없습니다. 다른 받침을 선택하세요.");
        history.Push((plate, selected));
        rack[plate] = destination;
        selected = -1;
        Built = System.Array.TrueForAll(rack, slot => slot == 2);
        Refresh();
        return (true, Built ? (allEast ? "상층 다리를 건너 입구로 돌아가세요." :
            "다리 완성. 다리 앞 2 + 3 버튼으로 하층 동쪽 길을 연결하세요.") : $"교량판 이동 {history.Count}회");
    }

    private void Refresh()
    {
        barrier.SetActive(!Built);
        downGate.SetActive(!Built);
        for (int i = 0; i < lamps.Length; i++)
            lamps[i].SetActive(i == selected);
        status.text = Built ? "조립 완료 · 오른쪽 다리로 이동" : selected < 0 ?
            "목표 C  |  맨 위 한 장씩  |  큰 판은 작은 판 아래에" :
            $"{(char)('A' + selected)}에서 옮길 곳 선택  ·  같은 버튼으로 취소";

        int[] levels = new int[3];
        for (int i = plates.Length - 1; i >= 0; i--)
        {
            float width = 1.08f + i * .42f;
            Transform plate = plates[i];
            if (Built)
            {
                plate.localScale = new Vector3(4.51f, .28f, width);
                plate.position = new Vector3(-2.75f + i * 4.5f, Height - .14f, 298);
            }
            else
            {
                int slot = rack[i];
                float lift = selected == slot && i == System.Array.IndexOf(rack, slot) ? .35f : 0;
                plate.localScale = new Vector3(width, .28f, 1);
                plate.position = new Vector3(-13 + 3 * slot, Height + .46f + levels[slot]++ * .34f + lift, 302);
            }
        }
    }
}
