using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class TransmissionHall : MonoBehaviour
{
    public const float Pitch = 2.6f, Rise = 6f;
    public const string Hint = "블록 앞면에 셀을 꽂고 왼쪽 경사로로 올라가세요.";
    [SerializeField] private Transform block, mount, carriage, modelLow, modelHigh;
    [SerializeField] private GameObject lowSample, highSample;
    [SerializeField] private GameObject leftGate, rightGate, exitGate, lowerLight, upperLight, cover, socketLight;
    private static readonly Vector3Int[] Directions =
        { Vector3Int.left, Vector3Int.forward, Vector3Int.back, Vector3Int.right };
    private static readonly string[] Arrows = { "←", "↑", "↓", "→" };

    // Keep both face normals on the integer grid. Rotation about an edge maps
    // the leading face to the floor and the top face to the leading side.
    private struct Pose
    {
        public Vector3Int at, copper, socket;
        public Quaternion Rotation => Quaternion.LookRotation(-socket, -copper);

        public Pose Roll(Vector3Int d)
        {
            Vector3Int Turn(Vector3Int face)
            {
                if (face == d) return Vector3Int.down;
                if (face == -d) return Vector3Int.up;
                if (face == Vector3Int.up) return d;
                if (face == Vector3Int.down) return -d;
                return face;
            }
            return new Pose { at = at + d, copper = Turn(copper), socket = Turn(socket) };
        }
    }

    private enum Motion { Still, Rolling, Rising }
    private Motion motion;
    private Pose pose, next;
    private Vector3 direction, rider;
    private bool upper, loaded;
    private float elapsed;
    internal bool Moving => motion != Motion.Still;
    private int Width => upper ? 5 : 3;
    private int Depth => upper ? 3 : 2;
    private bool AtTerminal(Pose p) => p.at.x == Width - 1 && p.at.z == 0;
    private bool Contact(Pose p) => AtTerminal(p) && p.copper == Vector3Int.down;
    private bool Aligned => Contact(pose) && pose.socket == Vector3Int.back;
    internal bool Ready => upper && !Moving && Aligned && !loaded;
    private bool Accessible => upper ? Aligned : pose.at == Vector3Int.zero &&
        pose.copper == Vector3Int.down && pose.socket == Vector3Int.back;
    private Vector3 Center => new Vector3((pose.at.x - (upper ? 0 : 2)) * Pitch,
        Pitch / 2 + (upper ? Rise : 0), pose.at.z * Pitch);

    internal void Restore()
    {
        pose = new Pose { copper = Vector3Int.down, socket = Vector3Int.back };
        upper = loaded = false;
        motion = Motion.Still;
        Snap();
    }

    private void Snap()
    {
        carriage.localPosition = Vector3.up * (upper ? Rise : 0);
        block.SetLocalPositionAndRotation(Center, pose.Rotation);
        modelLow.localRotation = modelHigh.localRotation = pose.Rotation;
        Refresh();
    }

    private void Refresh()
    {
        bool rising = motion == Motion.Rising;
        leftGate.SetActive(upper || rising);
        rightGate.SetActive(!upper || rising);
        lowerLight.SetActive(upper || rising || (!Moving && Contact(pose)));
        bool live = upper && !Moving && Contact(pose);
        upperLight.SetActive(live);
        cover.SetActive(!live);
        exitGate.SetActive(!live);
        socketLight.SetActive(loaded);
        lowSample.SetActive(loaded);
        highSample.SetActive(loaded);
    }

    private bool Legal(Pose p) => p.at.x >= 0 && p.at.x < Width && p.at.z >= 0 &&
        p.at.z < Depth && !(upper && p.at.x == 2 && p.at.z == 1);

    private static string Face(Vector3Int v)
    {
        if (v.y != 0) return v.y > 0 ? "윗면" : "바닥";
        if (v.x != 0) return v.x > 0 ? "오른쪽 →" : "왼쪽 ←";
        return v.z > 0 ? "안쪽 ↑" : "앞쪽 ↓";
    }

    private string Guide(Pose p)
    {
        if (!AtTerminal(p)) return upper ? "송전 단자에 구리판을 맞추고 셀을 앞쪽 ↓으로 돌리세요." :
            "오른쪽 앞 승강대에 구리판이 바닥을 향하게 놓으세요.";
        if (!Contact(p)) return "구리판이 바닥을 향해야 전기가 연결됩니다.";
        if (!upper) return "승강대 연결 · 오른쪽 탑승대에 올라 승강 버튼을 누르세요.";
        return p.socket == Vector3Int.back ? "송전 연결 · 오른쪽 경사로를 내려가 셀을 회수하세요." :
            "전기는 연결됐지만 셀이 반대편입니다. 앞쪽 ↓으로 돌려 오세요.";
    }

    private string Blocked(Action action, int tile)
    {
        if (Moving) return "장치 이동 중";
        if (action == Action.TransmissionExit) return Ready ? null : "전력 셀 회수 필요";
        if (action == Action.TransmissionLift)
            return upper ? "상층 고정됨" : !Contact(pose) ? "승강대 전원 필요" : null;
        if (tile < 0 || tile > 7 || tile / 4 != (upper ? 1 : 0)) return "다른 층의 장치입니다.";
        if (action == Action.TransmissionPort)
        {
            if (Ready) return "셀 회수 완료";
            if (Accessible) return null;
            if (upper && Contact(pose)) return "셀은 반대편 · 조작대로 돌아가세요.";
            return upper ? "송전 단자 연결 필요" : "블록을 장착 위치로 돌려놓으세요.";
        }
        if (!loaded) return upper ? "셀 회수 완료" : "장착구에 셀을 꽂으세요.";
        return Legal(pose.Roll(Directions[tile % 4])) ? null : "이 방향은 막혀 있습니다.";
    }

    internal string Prompt(WorkshopDevice device)
    {
        var reason = Blocked(device.Command, device.Tile);
        if (reason != null) return reason;
        if (device.Command == Action.TransmissionPort) return loaded ? "전력 셀 회수" : "전력 셀 장착";
        if (device.Command != Action.TransmissionRoll) return device.Label;
        int i = device.Tile % 4;
        Pose p = pose.Roll(Directions[i]);
        return $"{Arrows[i]}  구리판 {Face(p.copper)}  ·  셀 {Face(p.socket)}";
    }

    internal (bool accepted, string message) Use(Action action, int tile, WorkshopPlayer player,
        WorkshopCell cell, Transform hand)
    {
        string reason = Blocked(action, tile);
        if (reason != null) return (false, reason);
        if (action == Action.TransmissionPort)
        {
            if (cell.transform.parent != (loaded ? mount : hand)) return (false, "셀 위치를 확인하세요.");
            loaded = !loaded;
            cell.Attach(loaded ? mount : hand);
            Refresh();
            return (true, loaded ? "왼쪽 경사로 위 조작대에서 화살표를 조준하세요." :
                upper ? "셀 회수 완료 · 왼쪽 출구로 이동하세요." : Hint);
        }
        elapsed = 0;
        if (action == Action.TransmissionLift)
        {
            rider = transform.InverseTransformPoint(player.transform.position);
            if (Mathf.Abs(rider.x) > 1.43f || Mathf.Abs(rider.z + 13.6f) > 1.65f ||
                Mathf.Abs(rider.y - Pitch) > .24f) return (false, "노란선 안쪽에 올라서세요.");
            motion = Motion.Rising;
            Refresh();
            return (true, "블록 방향 유지 · 상층 오른쪽 조작대로 이동하세요.");
        }
        var d = Directions[tile % 4];
        direction = d;
        next = pose.Roll(d);
        motion = Motion.Rolling;
        Refresh();
        return (true, Guide(next));
    }

    internal void Tick(float dt, WorkshopPlayer player, FacilityAudio audio = null)
    {
        if (!Moving) return;
        elapsed += dt;
        bool rising = motion == Motion.Rising;
        float t = Mathf.Clamp01(elapsed / (rising ? 2.5f : .65f));
        float ease = Mathf.SmoothStep(0, 1, t);
        if (rising)
        {
            Vector3 shift = Vector3.up * (Rise * ease);
            carriage.localPosition = shift;
            block.localPosition = Center + shift;
            player.RideTo(transform.TransformPoint(rider + shift));
            if (t < 1) return;
            upper = true;
            pose.at = Vector3Int.zero;
        }
        else
        {
            Vector3 edge = Center + (direction - Vector3.up) * (Pitch / 2);
            Quaternion turn = Quaternion.AngleAxis(90 * ease, Vector3.Cross(Vector3.up, direction));
            block.SetLocalPositionAndRotation(edge + turn * (Center - edge), turn * pose.Rotation);
            modelLow.localRotation = modelHigh.localRotation = block.localRotation;
            if (t < 1) return;
            pose = next;
        }
        motion = Motion.Still;
        Snap();
        if (rising) audio?.Switch();
        else if (Contact(pose))
        {
            audio?.OpenDoor();
            if (upper && Aligned) audio?.Insert();
        }
    }

    internal void DrawHud(WorkshopDevice device)
    {
        bool preview = !Moving && device && device.Command == Action.TransmissionRoll &&
            Blocked(device.Command, device.Tile) == null;
        Pose future = preview ? pose.Roll(Directions[device.Tile % 4]) : next;
        float x = FacilityHud.Width - 306;
        string status = Ready ? "셀 회수 완료" : !loaded ? "장착 대기" :
            Moving ? "이동 중" : Contact(pose) ? "전원 연결" : "셀 장착";
        FacilityHud.Plate(new Rect(x, 44, 290, 173));
        GUI.Label(new Rect(x+12, 49, 270, 24), (upper ? "상층 · 송전 단자" : "하층 · 승강대") + "     " + status);
        for (int z = 0; z < Depth; z++)
        for (int i = 0; i < Width; i++)
        {
            if (upper && i == 2 && z == 1)
            {
                GUI.Label(new Rect(x+138,102,25,24), "×");
                continue;
            }
            bool target = i == Width-1 && z == 0;
            bool here = i == pose.at.x && z == pose.at.z;
            bool there = (preview || motion == Motion.Rolling) && future.at.x == i && future.at.z == z;
            var r = new Rect(x+145+(i-Width*.5f)*43, 75+(Depth-1-z)*26, 40, 24);
            var old = GUI.color;
            GUI.color = here ? new Color(.22f,.68f,1) : there ? new Color(.34f,1,.68f) :
                target ? new Color(1,.68f,.21f) : new Color(.27f,.32f,.36f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
            if (here || there || target)
            {
                var oldContent = GUI.contentColor;
                GUI.contentColor = Color.black;
                GUI.Label(new Rect(r.x+5,r.y+1,40,22), here ? "현재" : there ? "다음" : "단자");
                GUI.contentColor = oldContent;
            }
        }
        GUI.Label(new Rect(x+12,154,275,24), $"현재   구리판 {Face(pose.copper)}     소켓 {Face(pose.socket)}");
        GUI.Label(new Rect(x+12,181,275,24), preview || motion == Motion.Rolling ?
            $"다음   구리판 {Face(future.copper)}     소켓 {Face(future.socket)}" :
            upper ? "목표   구리판 바닥     소켓 앞쪽 ↓" : "목표   승강대에서 구리판 바닥");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(leftGate, rightGate, exitGate);
        room.Follow(block, carriage);
    }
}
