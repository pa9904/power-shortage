using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class TransferYard : MonoBehaviour
{
    internal const string Hint = "화물 재배치장 · 경사로 위 파란 소켓에 셀을 꽂아 1번 화물대에 실으세요.";
    public const float Deck = 3.6f;
    // The top row of the console faces the far dock. Zero is the empty slot.
    public static int[] Initial() => new[] { 4, 2, 5, 3, 0, 6, 7, 1, 8 };
    public static Vector3 Slot(int index) =>
        new Vector3((index % 3 - 1) * 3, Deck, 334.5f - index / 3 * 3);
    [SerializeField] private Transform[] loads;
    [SerializeField] private Transform mount;
    [SerializeField] private TextMesh[] labels;
    [SerializeField] private MeshRenderer[] keys;
    [SerializeField] private TextMesh status;
    [SerializeField] private Material empty, freight, platform, power;
    [SerializeField] private GameObject gateA, gateB, guardA, guardB, approvalLight;

    private enum Phase { Loading, AlignA, CrossA, Approved, AlignB, CrossB, Finished }
    private Phase phase;
    private int[] slots, baseline;
    private readonly Stack<int> history = new();
    private bool moving;
    internal bool Collected => phase == Phase.Finished;

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        moving = false;
        phase = completed ? Phase.Finished : Phase.Loading;
        slots = completed ? new[] { 4, 5, 1, 6, 0, 2, 7, 8, 3 } : Initial();
        SaveLayout();
        Snap();
    }

    private void SaveLayout()
    {
        baseline = (int[])slots.Clone();
        history.Clear();
    }

    private void Snap()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i] != 0) loads[slots[i] - 1].position = Slot(i);
        Refresh();
    }

    internal (bool accepted, string message) Use(Action action, int tile, WorkshopCell cell, Transform hand)
    {
        if (moving) return (false, "화물대가 멈춘 뒤 조작하세요.");
        if (Collected) return (false, "셀을 들고 갑문실 입구로 가세요.");
        switch (action)
        {
            case Action.YardFeed:
                if (phase != Phase.Loading || cell.transform.parent != hand)
                    return (false, "셀은 1번 화물대와 함께 이동합니다. B 출하선 끝에서 회수하세요.");
                cell.Attach(mount);
                phase = Phase.AlignA;
                Refresh();
                return (true, "빈칸 옆 화물을 선택하세요. 왼쪽 열을 아래부터 1, 2, 3으로 맞추세요.");
            case Action.YardApprove:
                if (phase != Phase.CrossA) return (false, "A 정비선 승인을 확인하세요.");
                phase = Phase.Approved;
                Refresh();
                return (true, "승인 완료. 같은 길로 돌아가 조작대 왼쪽의 B 전환 버튼을 누르세요.");
            case Action.YardRelease:
                if (phase != Phase.Approved) return (false, "먼저 A 정비선 끝의 승인이 필요합니다.");
                phase = Phase.AlignB;
                SaveLayout();
                Refresh();
                return (true, "이제 셀을 반대편으로 보내세요. 오른쪽 열을 아래부터 3, 2, 1로 맞추세요.");
            case Action.YardCollect:
                if (phase != Phase.CrossB || cell.transform.parent != mount)
                    return (false, "1번 화물대를 B 출하선 끝까지 보내세요.");
                cell.Attach(hand);
                phase = Phase.Finished;
                Refresh();
                return (true, "셀 회수 완료. 갑문실 입구 단말을 사용하세요.");
        }
        if (phase != Phase.AlignA && phase != Phase.AlignB)
            return (false, status.text);
        if (action == Action.YardReset)
        {
            slots = (int[])baseline.Clone();
            history.Clear();
            Snap();
            return (true, "현재 작업만 초기화했습니다.");
        }
        int gap = System.Array.IndexOf(slots, 0);
        if (action == Action.YardUndo)
        {
            if (history.Count == 0) return (false, "되돌릴 이동이 없습니다.");
            tile = history.Pop();
        }
        else
        {
            if (action != Action.YardSlide || tile < 0 || tile >= 9 ||
                Mathf.Abs(gap / 3 - tile / 3) + Mathf.Abs(gap % 3 - tile % 3) != 1)
                return (false, "빈칸과 상하좌우로 붙은 화물만 밀 수 있습니다.");
            history.Push(gap);
        }
        StartCoroutine(Slide(tile, gap));
        int Next(int i) => i == gap ? slots[tile] : i == tile ? 0 : slots[i];
        if (phase == Phase.AlignA && Next(6) == 1 && Next(3) == 2 && Next(0) == 3)
            return (true, "정비선 정렬 완료. 왼쪽 통로를 건너 출하 승인을 받으세요.");
        if (phase == Phase.AlignB && Next(8) == 3 && Next(5) == 2 && Next(2) == 1)
            return (true, "출하선 정렬 완료. 오른쪽 통로를 건너 셀을 회수하세요.");
        return (true, $"이동 {history.Count}회 · 빈칸과 붙은 화물을 선택하세요.");
    }

    private IEnumerator Slide(int from, int to)
    {
        moving = true;
        Transform load = loads[slots[from] - 1];
        for (float t = 0; t < 1; t += Time.deltaTime / .32f)
        {
            load.position = Vector3.Lerp(Slot(from), Slot(to), Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        load.position = Slot(to);
        slots[to] = slots[from];
        slots[from] = 0;
        moving = false;
        if (phase == Phase.AlignA && slots[6] == 1 && slots[3] == 2 && slots[0] == 3)
            phase = Phase.CrossA;
        if (phase == Phase.AlignB && slots[8] == 3 && slots[5] == 2 && slots[2] == 1)
            phase = Phase.CrossB;
        Refresh();
    }

    private void Refresh()
    {
        bool a = phase == Phase.CrossA || phase == Phase.Approved;
        bool b = phase >= Phase.CrossB;
        gateA.SetActive(!a);
        gateB.SetActive(!b);
        guardA.SetActive(a);
        guardB.SetActive(b);
        approvalLight.SetActive(phase >= Phase.Approved);
        status.text = phase switch
        {
            Phase.Loading => "오른쪽 소켓에 전력 셀 장착",
            Phase.AlignA => "A 왼쪽 열   위 3 · 2 · 1 아래",
            Phase.CrossA => "A 정비선을 건너 출하 승인",
            Phase.Approved => "입구 조작대 왼쪽에서 B 전환",
            Phase.AlignB => "B 오른쪽 열   위 1 · 2 · 3 아래",
            Phase.CrossB => "B 출하선을 건너 셀 회수",
            _ => "갑문실 입구 개방"
        };
        for (int i = 0; i < slots.Length; i++)
        {
            int id = slots[i];
            labels[i].text = id == 0 ? "빈칸" : id > 3 ? "화물" : id.ToString();
            keys[i].sharedMaterial = id == 0 ? empty : id > 3 ? freight : id == 1 ? power : platform;
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(gateA, gateB, guardA, guardB);
        room.Follow(loads);
    }
}
