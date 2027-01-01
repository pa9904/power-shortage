using UnityEngine;

public sealed class ThawHall : MonoBehaviour
{
    public const string Hint = "해빙 제어실 · 가열하면 문은 열리고 얼음다리는 녹습니다. 셀을 들고 9번 출구로 가세요.";
    // Platforms are numbered from the entrance row. Positive links are frozen doors,
    // negative links are ice bridges. The magnitude identifies circuit A, B or C.
    private static readonly int[] links = { -1, 3, 1, -2, -2, 3, 3, 2, -3, -3, 3, 3 };
    private static readonly string[] pairs = { "A↔B", "", "A↔C", "B↔C", "A↔B", "", "B↔C", "", "" };
    public static int From(int edge) => edge < 6 ? edge / 2 * 3 + edge % 2 : edge - 6;
    public static int To(int edge) => From(edge) + (edge < 6 ? 1 : 3);
    public static int Circuit(int edge) => Mathf.Abs(links[edge]) - 1;
    public static bool IsDoor(int edge) => links[edge] > 0;
    public static bool Open(int edge, int hot) => (Circuit(edge) == hot) == IsDoor(edge);
    public static string Pair(int platform) => pairs[platform];
    public static Vector3 Center(int node) => new Vector3((node % 3 - 1) * 16, 4 + node / 3 * 2.4f, 1228 + node / 3 * 16);
    public static int Swap(int platform, int hot)
    {
        if (platform < 0 || platform >= pairs.Length || pairs[platform].Length == 0) return -1;
        int a = pairs[platform][0] - 'A', b = pairs[platform][2] - 'A';
        return hot == a ? b : hot == b ? a : -1;
    }

    [SerializeField] private Transform[] sockets, movingParts;
    [SerializeField] private GameObject[] barriers;
    [SerializeField] private MeshRenderer[] pipes;
    [SerializeField] private Material warm, cold;
    [SerializeField] private GameObject shutter;
    private const float Duration = 1.8f;
    private int hot, next, installed;
    private float elapsed;
    internal bool Changing => hot != next;
    internal bool Ready => !Changing && hot == 2 && installed < 0;

    public void Restore(bool complete)
    {
        installed = -1;
        hot = next = complete ? 2 : 0;
        elapsed = 0;
        Position(1);
        Refresh();
    }

    private void Position(float t)
    {
        for (int i = 0; i < links.Length; i++)
        {
            float open = Mathf.SmoothStep(Open(i,hot) ? 1 : 0, Open(i,next) ? 1 : 0, t);
            var p = (Center(From(i)) + Center(To(i))) * .5f;
            p.y -= IsDoor(i) ? 4.6f * open : 5f * (1-open);
            movingParts[i].position = p;
        }
    }

    private void Refresh()
    {
        for (int i = 0; i < links.Length; i++)
        {
            if (barriers[i]) barriers[i].SetActive(!Open(i,hot) || !Open(i,next));
            pipes[i].sharedMaterial = Circuit(i) == next ? warm : cold;
        }
        shutter.SetActive(!Ready);
    }

    internal void Tick(float dt)
    {
        if (!Changing) return;
        elapsed = Mathf.Min(Duration,elapsed + dt);
        Position(elapsed/Duration);
        if (elapsed < Duration) return;
        hot = next;
        Refresh();
    }

    internal (bool accepted, string message) Use(int node, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Changing) return (false,"열전달 중 · 셀 잠김");
        if (node < 0 || node >= sockets.Length || !sockets[node]) return (false,"연결할 소켓이 없습니다.");
        if (node == installed)
        {
            cell.Attach(hand);
            installed = -1;
            Refresh();
            return (true,$"셀 회수 완료 · {(char)('A'+hot)} 회로 가열 유지");
        }
        if (installed >= 0 || cell.transform.parent != hand) return (false,"이전 소켓에서 셀을 회수하세요.");
        var delta = player.transform.position - Center(node);
        if (Mathf.Abs(delta.x) > 3.6f || Mathf.Abs(delta.z) > 3.6f)
            return (false,"발판 안쪽으로 이동한 뒤 연결하세요.");
        int destination = Swap(node,hot);
        if (destination < 0) return (false,$"현재 {(char)('A'+hot)} 회로에 열이 있습니다. 이 소켓은 {Pair(node)} 전용입니다.");
        cell.Attach(sockets[node]);
        installed = node;
        next = destination;
        elapsed = 0;
        Refresh();
        return (true,"전환 후 같은 소켓에서 셀을 회수하세요.");
    }

    internal string Prompt(int node)
    {
        if (Changing) return "열전달 중";
        if (installed == node) return "전력 셀 회수";
        if (installed >= 0) return $"{installed+1}번에서 셀 회수";
        int dest = Swap(node,hot);
        return dest < 0 ? "가열 회로 연결 필요" : $"열 이동  {(char)('A'+hot)} → {(char)('A'+dest)}";
    }

    internal void DrawHud(WorkshopPlayer player)
    {
        Vector3 p = player.transform.position;
        int column = Mathf.Clamp(Mathf.RoundToInt(p.x/16)+1,0,2);
        int row = Mathf.Clamp(Mathf.RoundToInt((p.z-1228)/16),0,2);
        var device = player.TargetDevice();
        int preview = installed < 0 && device && device.Command == WorkshopDevice.Action.ThawPump
            ? Swap(device.Tile,hot) : -1;
        ThawMap.Draw(3*row+column,hot,preview,player.transform.eulerAngles.y);
        string status = Changing ? $"열 이동 중  {(char)('A'+hot)} → {(char)('A'+next)}" :
            installed >= 0 ? $"{installed+1}번 소켓에서 셀 회수" : "목표 · 셀을 들고 9번 출구로";
        GUI.Box(new Rect(16,Screen.height-48,252,32),status);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutter);
        room.Follow(movingParts);
    }
}
