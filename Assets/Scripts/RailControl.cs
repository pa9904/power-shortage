using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class RailControl : MonoBehaviour
{
    internal const string Hint = "화차 관제실 · 왼쪽 소켓에 셀을 넣고 중앙의 1번 관제대를 사용하세요.";
    // Rows run from the far side to the operator. A starts closed, B starts open.
    private static readonly string[][] Maps =
    {
        new[] { "#.E#2", "#....", "....1", "....#", "..S.#" },
        new[] { "2.AE..", "...#3.", ".#...B", "....#1", "......", "#X.S.#" }
    };
    public static int Size(int track) => Maps[track].Length;
    public static char Tile(int track, int index) => Maps[track][index / Size(track)][index % Size(track)];
    public static Vector3 Position(int track, int index)
    {
        int n = Size(track);
        return new Vector3((index % n - n / 2) * 2.4f, 1.5f, (track == 0 ? 403.8f : 426.2f) - index / n * 2.4f);
    }
    private static int StartSlot(int track) => (Size(track) - 1) * Size(track) + Size(track) / 2;

    [SerializeField] private Transform cart, mount, delivery;
    [SerializeField] private GameObject gateA, gateB, firstFence, secondFence;
    private readonly Stack<(int slot, int stamps, bool flipped)> history = new();
    private int track, slot, stamps;
    private bool flipped, loaded, moving, delivered;
    internal bool Moving => moving;
    private Camera view;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private string note;
    internal bool Driving => view != null;
    internal bool Collected { get; private set; }
    internal string ReturnHint => delivered ? "도착 완료. 오른쪽 통로 끝에서 셀을 회수하세요." :
        track == 0 ? "1번 관제대에서 E로 운전을 계속하세요." : "오른쪽 통로를 따라 2번 관제대로 가세요.";

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        Leave();
        moving = loaded = false;
        Collected = delivered = completed;
        track = completed ? 1 : 0;
        ResetTrack();
        if (completed) cart.position = delivery.position;
    }

    internal void ResetTrack()
    {
        history.Clear();
        slot = StartSlot(track);
        stamps = 0;
        flipped = false;
        note = track == 0 ? "장애물 앞까지 미끄러집니다. 번호 칸 위에 멈추세요." :
            "X에서 정차하면 A와 B 차단기가 서로 바뀝니다.";
        Apply();
    }

    private void Apply()
    {
        cart.position = Position(track, slot);
        gateA.SetActive(!flipped);
        gateB.SetActive(flipped);
        firstFence.SetActive(track == 0);
        secondFence.SetActive(!delivered);
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (Driving || moving) return (false, "관제 중입니다.");
        if (Collected) return (false, "균형 승강실 단말을 사용하세요.");
        if (action == Action.RailFeed)
        {
            if (loaded || cell.transform.parent != hand) return (false, "셀은 화차에 실려 있습니다.");
            cell.Attach(mount);
            loaded = true;
            return (true, "셀 장착 완료. 중앙의 1번 관제대에서 E를 누르세요.");
        }
        if (!loaded) return (false, "왼쪽 파란 소켓에 셀을 꽂으세요.");
        if (action == Action.RailCollect && delivered && cell.transform.parent == mount)
        {
            cell.Attach(hand);
            Collected = true;
            return (true, "셀을 회수했습니다. 균형 승강실 단말을 사용하세요.");
        }
        if (delivered || (track == 0 ? action != Action.RailFirst : action != Action.RailSecond))
            return (false, ReturnHint);
        view = Camera.main;
        originalPosition = view.transform.localPosition;
        originalRotation = view.transform.localRotation;
        view.transform.SetPositionAndRotation(track == 0 ? new Vector3(0, 19, 399) : new Vector3(-1.2f, 19, 420.2f),
            Quaternion.Euler(90, 0, 0));
        view.orthographic = true;
        view.orthographicSize = Size(track) * 1.2f * Mathf.Max(1.44f, 1.12f / view.aspect);
        return (true, ReturnHint);
    }

    internal void Leave()
    {
        if (!Driving) return;
        view.orthographic = false;
        view.transform.localPosition = originalPosition;
        view.transform.localRotation = originalRotation;
        view = null;
    }

    internal void ReadInput()
    {
        if (moving) return;
        if (Input.GetKeyDown(KeyCode.E)) Leave();
        else if (Input.GetKeyDown(KeyCode.T)) ResetTrack();
        else if (Input.GetKeyDown(KeyCode.Z)) Undo();
        else if (Input.GetKeyDown(KeyCode.W)) Drive(Vector2Int.up);
        else if (Input.GetKeyDown(KeyCode.S)) Drive(Vector2Int.down);
        else if (Input.GetKeyDown(KeyCode.A)) Drive(Vector2Int.left);
        else if (Input.GetKeyDown(KeyCode.D)) Drive(Vector2Int.right);
    }

    internal void Undo()
    {
        if (!Driving || moving || !history.TryPop(out var previous)) return;
        (slot, stamps, flipped) = previous;
        Apply();
        note = "직전 정차 위치와 차단기 상태를 복구했습니다.";
    }

    internal bool Drive(Vector2Int direction)
    {
        if (!Driving || moving || direction.sqrMagnitude != 1) return false;
        int n = Size(track);
        int end = slot;
        while (true)
        {
            int x = end % n + direction.x, row = end / n - direction.y;
            if (x < 0 || x >= n || row < 0 || row >= n) break;
            int next = row * n + x;
            char tile = Tile(track, next);
            if (tile == '#' || tile == (flipped ? 'B' : 'A')) break;
            end = next;
        }
        if (end == slot)
        {
            note = "막힌 방향입니다. 다른 방향을 선택하세요.";
            return false;
        }
        history.Push((slot, stamps, flipped));
        StartCoroutine(Run(end));
        return true;
    }

    private IEnumerator Run(int end)
    {
        moving = true;
        note = "운행 중";
        yield return Travel(Position(track, end));
        slot = end;
        char tile = Tile(track, slot);
        note = "정차 완료";
        if (tile == 'X')
        {
            flipped = !flipped;
            note = flipped ? "A 개방 · B 차단" : "A 차단 · B 개방";
        }
        if (tile == '1' + stamps)
        {
            stamps++;
            note = $"{stamps}번 검사 완료";
        }
        else if (char.IsDigit(tile) && tile > '1' + stamps) note = $"{stamps + 1}번부터 검사하세요.";
        Apply();
        if (tile == 'E' && stamps == track + 2)
        {
            note = track == 0 ? "검사 완료 · 2번 선로로 이송 중" : "출고대로 이송 중";
            yield return Travel(track == 0 ? Position(1, StartSlot(1)) : delivery.position);
            if (track == 0)
            {
                track = 1;
                ResetTrack();
            }
            else
            {
                delivered = true;
                secondFence.SetActive(false);
            }
            Leave();
        }
        else if (tile == 'E') note = $"{stamps + 1}번 검사 후 돌아오세요.";
        moving = false;
    }

    private IEnumerator Travel(Vector3 to)
    {
        var start = cart.position;
        float duration = .18f + Vector3.Distance(start, to) / 16;
        for (float t = 0; t < 1; t += Time.deltaTime / duration)
        {
            cart.position = Vector3.Lerp(start, to, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        cart.position = to;
    }

    internal void DrawHud(string time)
    {
        int n = Size(track);
        float w = FacilityHud.Width;
        string next = stamps == track + 2 ? "출고" : $"{stamps + 1}번";
        string gates = track == 1 ? (flipped ? "   A 개방 / B 차단" : "   A 차단 / B 개방") : "";
        FacilityHud.Plate(new Rect(16,12,w-32,42));
        FacilityHud.Text(new Rect(30,12,240,42),$"화차 관제실   {track+1}호선",17,FacilityHud.Accent,true);
        FacilityHud.Text(new Rect(210,12,w-420,42),$"다음 정차   {next}     /     검사   {stamps}/{track+2}{gates}",
            16,FacilityHud.TextColor,true,true);
        FacilityHud.Text(new Rect(w-202,12,180,42),time,17,FacilityHud.TextColor,true,true);
        var strip=new Rect(16,58,FacilityHud.Measure(note,15)+32,34);
        FacilityHud.Plate(strip);
        FacilityHud.Text(strip,note,15,FacilityHud.Hint,false,true);
        FacilityHud.Controls(true,false,false);
        for (int i = 0; i < n * n; i++)
        {
            char c = Tile(track, i);
            if (c == '.' || c == '#') continue;
            Vector3 p = view.WorldToScreenPoint(Position(track, i));
            string tag = c switch
            {
                'S' => "출발", 'E' => "출고", 'X' => "X 전환",
                'A' or 'B' => c + (c == (flipped ? 'B' : 'A') ? " 닫힘" : " 열림"),
                _ => c <= '0' + stamps ? c + " 완료" : c + "번"
            };
            var badge = new Rect(p.x/FacilityHud.Scale-35,FacilityHud.Height-p.y/FacilityHud.Scale-14,70,28);
            FacilityHud.Block(badge,FacilityHud.Glass,4);
            FacilityHud.Text(badge,tag,14, c == 'E' || c == '1'+stamps ? FacilityHud.Accent : FacilityHud.TextColor,true,true);
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(gateA, gateB, firstFence, secondFence);
        room.Follow(cart);
    }
}
