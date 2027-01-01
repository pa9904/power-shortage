using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class FreightCanal : MonoBehaviour
{
    internal const string Hint = "화물 갑문실 · 오른쪽 파란 소켓에 셀을 꽂고 A 조작대에서 수위를 맞추세요.";
    [SerializeField] private Transform boat, mount;
    [SerializeField] private Transform[] water, gates;
    [SerializeField] private GameObject[] fences, lamps;
    [SerializeField] private GameObject boardingGate;
    [SerializeField] private TextMesh[] gauges, targets;

    private readonly int[] levels = { 0, 4, 0, 4 };
    private readonly int[] baseline = new int[4];
    private readonly Stack<int> history = new();
    private readonly int[] goals = { 2, 3, 1, 4 };
    private int dock;
    private bool powered, busy, moored;
    internal bool Collected { get; private set; }

    private string Goal => dock == 3 ? "D 4  ·  A 0" :
        $"{(char)('A' + dock)} {goals[dock]}  ·  {(char)('B' + dock)} {goals[dock]}";
    private bool Ready => levels[dock] == goals[dock] &&
        (dock == 3 ? levels[0] == 0 : levels[dock + 1] == goals[dock]);

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        busy = powered = false;
        Collected = moored = completed;
        dock = completed ? 3 : 0;
        levels[0] = levels[2] = 0;
        levels[1] = levels[3] = 4;
        SaveDock();
        foreach (var gate in gates) SetGate(gate, 0);
        Snap();
    }

    private void SaveDock()
    {
        levels.CopyTo(baseline, 0);
        history.Clear();
    }

    internal (bool accepted, string message) Use(Action action, int station, WorkshopCell cell, Transform hand)
    {
        if (busy) return (false, "펌프나 바지선이 멈춘 뒤 조작하세요.");
        if (Collected) return (false, "화차 관제실 입구로 가세요.");
        if (action == Action.CanalFeed)
        {
            if (powered || cell.transform.parent != hand)
                return (false, "셀은 바지선에 있습니다. D 선착장에서 회수하세요.");
            cell.Attach(mount);
            powered = true;
            Refresh();
            return (true, "화살표 방향으로 물 한 칸을 옮깁니다. A와 B를 각각 2로 맞추세요.");
        }
        if (!powered || cell.transform.parent != mount)
            return (false, "입구 소켓에 셀을 꽂으세요.");
        if (action == Action.CanalCollect)
        {
            if (!moored) return (false, "먼저 바지선을 고정하세요.");
            cell.Attach(hand);
            powered = false;
            Collected = true;
            Refresh();
            return (true, "회수 완료. 화차 관제실 입구 단말을 사용하세요.");
        }
        if (moored) return (false, "고정된 바지선을 건너 셀을 회수하세요.");
        if (station != dock) return (false, $"{(char)('A' + dock)} 조작대로 이동하세요.");
        if (action == Action.CanalOpen)
        {
            if (!Ready) return (false, $"목표 수위  {Goal}");
            if (dock == 3)
            {
                moored = true;
                Refresh();
                return (true, "접안 완료. 열린 난간 사이로 바지선을 건너 셀을 회수하세요.");
            }
            StartCoroutine(Transit());
            return (true, "수문 개방 중. 바지선이 정박하면 옆 통로로 따라가세요.");
        }
        if (action == Action.CanalReset)
        {
            baseline.CopyTo(levels, 0);
            history.Clear();
            Snap();
            return (true, "현재 선착장에 도착했을 때의 수위로 복구했습니다.");
        }
        int from, to;
        if (action == Action.CanalUndo)
        {
            if (history.Count == 0) return (false, "되돌릴 이송이 없습니다.");
            to = history.Pop();
            from = (to + 1) % 4;
        }
        else
        {
            if (action < Action.PumpAB || action > Action.PumpDA) return (false, "");
            from = action - Action.PumpAB;
            to = (from + 1) % 4;
            if (levels[from] == 0) return (false, $"{(char)('A' + from)} 수로가 비었습니다.");
            if (levels[to] == 4) return (false, $"{(char)('A' + to)} 수로가 가득 찼습니다.");
            history.Push(from);
        }
        levels[from]--;
        levels[to]++;
        StartCoroutine(Pump(from, to));
        return (true, Ready ? (dock == 3 ? "접안 높이 도달. 고정 버튼을 누르세요." :
            "수위 일치. 수문 버튼을 누르세요.") : $"목표  {Goal}   |   이송 {history.Count}회");
    }

    private IEnumerator Pump(int from, int to)
    {
        busy = true;
        for (float t = 0; t < 1; t += Time.deltaTime / .45f)
        {
            float delta = 1 - Mathf.SmoothStep(0, 1, t);
            Draw(from, levels[from] + delta);
            Draw(to, levels[to] - delta);
            yield return null;
        }
        busy = false;
        Snap();
    }

    private IEnumerator Transit()
    {
        busy = true;
        var gate = gates[dock];
        for (float t = 0; t < 1; t += Time.deltaTime / .6f)
        {
            SetGate(gate, t);
            yield return null;
        }
        SetGate(gate, 1);
        var origin = boat.position;
        for (float t = 0; t < 1; t += Time.deltaTime / 2)
        {
            boat.position = origin + Vector3.forward * (10 * Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        boat.position = origin + Vector3.forward * 10;
        for (float t = 0; t < 1; t += Time.deltaTime / .6f)
        {
            SetGate(gate, 1 - t);
            yield return null;
        }
        SetGate(gate, 0);
        dock++;
        SaveDock();
        busy = false;
        Snap();
    }

    private static void SetGate(Transform gate, float open) =>
        gate.position = new Vector3(0, 2.5f - 6 * open, gate.position.z);

    private void Draw(int index, float level)
    {
        float surface = .05f + level * .75f;
        water[index].position = new Vector3(0, surface - .12f, 350 + 10 * index);
        if (index == dock) boat.position = water[index].position + Vector3.up * .67f;
    }

    private void Snap()
    {
        for (int i = 0; i < 4; i++) Draw(i, levels[i]);
        Refresh();
    }

    private void Refresh()
    {
        boardingGate.SetActive(!moored);
        for (int i = 0; i < fences.Length; i++) fences[i].SetActive(i >= dock);
        for (int i = 0; i < 4; i++)
        {
            lamps[i].SetActive(i == dock && powered && !moored);
            gauges[i].text = $"A  {levels[0]}     B  {levels[1]}     C  {levels[2]}     D  {levels[3]}";
            targets[i].text = i < dock ? "통과 완료" : i > dock ? "바지선 대기" :
                Collected ? "화차 관제실 입구 개방" : moored ? "접안 완료 · 셀 회수" :
                !powered ? "입구 소켓에 셀 장착" : $"목표  {Goal}   {(Ready ? "· 준비 완료" : "")}";
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(boardingGate);
        room.Gate(fences);
        room.Follow(boat);
    }
}
