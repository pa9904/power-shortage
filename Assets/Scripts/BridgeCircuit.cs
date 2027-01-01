using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class BridgeCircuit : MonoBehaviour
{
    public const float Height = 4.2f;
    [SerializeField] private GameObject upGate, downGate, barrier, firstHalf, secondHalf;
    [SerializeField] private TextMesh status;
    [SerializeField] private TextMesh[] labels;
    [SerializeField] private MeshRenderer[] tiles;
    [SerializeField] private Material idle, live, head, gate;
    private readonly List<int> path = new();
    private int board;
    internal bool Built { get; private set; }

    // Row-major. Positive masks flip a pair. Gates use signed bits (+east, -west).
    private static readonly int[][] Switches = {
        new[] { 0,6,0,0,0,0,3,0,0,0,0,3,0,0,3,0 },
        new[] { 0,0,0,0,0,0,0,5,5,0,0,3,0,6,0,0,3,0,0,0,0,0,0,5,0 }
    };
    private static readonly int[][] Gates = {
        new[] { -4,0,0,0,0,0,0,0,0,-1,0,0,0,0,0,0 },
        new[] { 0,-1,0,0,0,2,2,0,0,0,0,0,0,0,0,0,0,0,2,-1,0,0,0,0,0 }
    };
    private int Size => board + 4;
    private int Exit => board == 0 ? 7 : 4;
    private int Current => path[path.Count - 1];

    internal void Restore(bool completed)
    {
        Built = completed;
        board = completed ? 1 : 0;
        BeginBoard();
    }

    private void BeginBoard()
    {
        path.Clear();
        path.Add(Size * (Size - 1));
    }

    private static string GateName(int bit) =>
        (bit > 0 ? "B" : "A") + (Mathf.Abs(bit) == 4 ? "3" : Mathf.Abs(bit) == 2 ? "2" : "1");

    private bool Adjacent(int tile) => tile >= 0 && tile < Size * Size &&
        Mathf.Abs(Current / Size - tile / Size) + Mathf.Abs(Current % Size - tile % Size) == 1;

    internal int PreviewMask(Action action, int tile, out bool undo)
    {
        undo = path.Count > 1 && (action == Action.CircuitUndo ||
            (action == Action.CircuitTile && tile == path[path.Count - 2]));
        if (undo) return Switches[board][Current];
        return action == Action.CircuitTile && Adjacent(tile) && !path.Contains(tile)
            ? Switches[board][tile] : 0;
    }

    private void Undo(ref int layout)
    {
        layout ^= Switches[board][Current];
        path.RemoveAt(path.Count - 1);
    }

    internal (bool, string) Use(Action action, int tile, ref int layout)
    {
        if (Built)
            return (false, "두 회로가 고정됐습니다. 상층 다리를 건너세요.");
        if (action == Action.CircuitReset)
        {
            while (path.Count > 1) Undo(ref layout);
            return (true, "현재 회로와 하층 교량을 이 판의 시작 상태로 되돌렸습니다.");
        }
        if (action == Action.CircuitUndo || (path.Count > 1 && tile == path[path.Count - 2]))
        {
            if (path.Count == 1)
                return (false, "시작점입니다.");
            Undo(ref layout);
            return (true, "한 칸 되돌렸습니다.");
        }
        if (!Adjacent(tile))
            return (false, "노란 칸에서 상하좌우로 한 칸씩 연결하세요.");
        if (path.Contains(tile))
            return (false, "이미 연결된 칸입니다. 바로 전 칸을 선택하면 되돌립니다.");
        if (tile == Exit && path.Count != Size * Size - 1)
            return (false, "끝 칸은 다른 칸을 모두 연결한 뒤에 들어갈 수 있습니다.");
        int requirement = Gates[board][tile];
        if (requirement != 0 && ((layout & Mathf.Abs(requirement)) != 0) != (requirement > 0))
            return (false, $"{GateName(requirement)} 미접속. 전환 칸을 먼저 지나 상단에 {GateName(requirement)}를 표시하세요.");
        layout ^= Switches[board][tile];
        path.Add(tile);
        if (tile != Exit)
            return (true, $"연결 {path.Count} / {Size * Size}  ·  이전 칸을 누르면 한 칸 취소");
        if (board == 0)
        {
            board++;
            BeginBoard();
            return (true, "다리 절반이 펼쳐졌습니다. 이어진 하층 배치로 두 번째 회로를 연결하세요.");
        }
        Built = true;
        return (true, "B 출하선 연결 완료. 오른쪽 다리를 건너 입구에서 교량을 고정하세요.");
    }

    internal void UpdateRoute(bool authorized, int layout)
    {
        upGate.SetActive(!authorized);
        barrier.SetActive(!Built);
        downGate.SetActive(!Built);
        firstHalf.SetActive(board == 1);
        secondHalf.SetActive(Built);
        status.text = Built ? "연결 완료  ·  오른쪽 다리로 이동" :
            $"회로 {board + 1}/2    접속  {LinkedBridges.Contacts(layout)}    연결 {path.Count}/{Size * Size}";
        for (int i = 0; i < tiles.Length; i++)
        {
            bool active = i < Size * Size;
            tiles[i].gameObject.SetActive(active);
            if (!active) continue;
            int mask = Switches[board][i], check = Gates[board][i];
            tiles[i].sharedMaterial = Built ? live : i == Current ? head : path.Contains(i) ? live :
                check != 0 ? gate : idle;
            labels[i].text = Built ? "" : i == Exit ? "끝" : mask != 0 ? LinkedBridges.Arrows(mask) : check != 0 ? GateName(check) :
                i == Current ? "현" : "·";
            tiles[i].transform.position = new Vector3(-10 + (i % Size - (Size - 1) * .5f) * .48f,
                Height + 1.55f + ((Size - 1) * .5f - i / Size) * .43f, 300);
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(upGate, downGate, barrier);
        room.Deck(firstHalf, secondHalf);
    }
}
