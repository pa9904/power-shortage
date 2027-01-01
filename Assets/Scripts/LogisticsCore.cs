using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class LogisticsCore : MonoBehaviour
{
    public const float Floor = FerryHall.Height, Rise = 4.4f;
    public const string Hint = "중앙 물류 통제실 · 최종 부두 접안 신호 대기";
    public static float Dock(int index) => index == 0 ? 655 : index == 1 ? 682.5f : 696;

    [SerializeField] private Transform cabin, liftMount, pumpMount, ship, engine, water, pontoon;
    [SerializeField] private GameObject shaftGate, landingGate, rampGate, brakeBar, floodGate, upperGate, farGate, pin, shutter;
    [SerializeField] private TextMesh levelSign, cargoSign, lockSign;
    private bool high, upstairs, braked, pinned, busy;
    private int berth;
    internal bool Riding { get; private set; }
    internal bool Received { get; private set; }

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        Riding = busy = false;
        high = !complete;
        upstairs = braked = pinned = Received = complete;
        berth = complete ? 2 : 0;
        SetHeight(cabin, upstairs ? Rise : 0);
        ship.position = new Vector3(0, Floor, Dock(berth));
        SetLevel(high ? Rise : 0);
        Refresh();
    }

    private static void SetHeight(Transform part, float offset)
    {
        var p = part.position;
        part.position = new Vector3(p.x, Floor + offset, p.z);
    }

    private void SetLevel(float y)
    {
        SetHeight(water, y - .72f);
        SetHeight(ship, y);
        SetHeight(pontoon, pinned ? Rise : y);
    }

    private void Refresh()
    {
        shaftGate.SetActive(upstairs && !braked);
        landingGate.SetActive(!upstairs);
        rampGate.SetActive(!braked);
        brakeBar.SetActive(braked);
        floodGate.SetActive(high);
        upperGate.SetActive(!high && !pinned);
        farGate.SetActive(!high && !pinned);
        pin.SetActive(pinned);
        shutter.SetActive(!Received);
        levelSign.text = high ? "만수 · 상층" : "저수 · 하층";
        cargoSign.text = Received ? "최종 부두 · 인수 완료" :
            berth == 0 ? "화물선 · 입구" : berth == 1 ? "화물선 · 중계 부두" : "화물선 · 최종 부두";
        lockSign.text = pinned ? "부교 고정" : "부교 자유";
    }

    private bool OnLift(WorkshopPlayer player)
    {
        Vector3 p = player.transform.position - cabin.position;
        return Mathf.Abs(p.x) < 2.6f && Mathf.Abs(p.z) < 2.6f && Mathf.Abs(p.y) < .4f;
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (busy) return (false, "장치 작동 중");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.CoreLift:
                if (!OnLift(player)) return (false, "탑승 감지 안 됨");
                if (holder == liftMount)
                {
                    cell.Attach(hand);
                    if (!braked) StartCoroutine(Ride(player, false));
                    return (true, braked ? "상층 고정 · 전원 분리" : "브레이크 해제 · 하강");
                }
                if (upstairs || holder != hand) return (false, "리프트 대기");
                cell.Attach(liftMount);
                StartCoroutine(Ride(player, true));
                return (true, "리프트 상승");

            case Action.CoreBrake:
                if (!upstairs || braked) return (false, braked ? "브레이크 잠김" : "상층 정차 대기");
                braked = true;
                Refresh();
                return (true, "상층 고정 · 정비 경사로 개방");

            case Action.CorePump:
                if (holder == pumpMount)
                {
                    cell.Attach(hand);
                    return (true, "펌프 정지 · 수위 유지");
                }
                if (holder != hand) return (false, "펌프 전원 없음");
                cell.Attach(pumpMount);
                return ChangeLevel();

            case Action.CorePin:
                if (!high || pinned) return (false, pinned ? "부교 고정 상태" : "고정쇠 높이 불일치");
                pinned = true;
                Refresh();
                return (true, "부교 잠금 · 수면과 분리");

            case Action.CoreValve:
                if (berth != 2) return (false, "평형 밸브 잠김 · 최종 부두 접안 대기");
                return ChangeLevel();

            case Action.CoreEngine:
                if (holder == engine)
                {
                    cell.Attach(hand);
                    Received = berth == 2;
                    Refresh();
                    return (true, Received ? "최종 부두 인수 완료 · 상층 통제실 개방" : "화물선 전원 분리");
                }
                if (Received || holder != hand) return (false, "동력 소켓 대기");
                cell.Attach(engine);
                return (true, "화물선 동력 연결");

            case Action.CoreLaunch:
            case Action.CoreRelay:
                int origin = action == Action.CoreLaunch ? 0 : 1;
                if (berth != origin) return (false, "정박한 화물선 없음");
                if (holder != engine) return (false, "화물선 동력 없음");
                if (high && berth == 0) return (false, "교각 아래 높이 부족");
                if (!high && berth == 1) return (false, "수중 턱 · 수심 부족");
                StartCoroutine(Sail());
                return (true, "화물선 운항 중");
            default:
                return (false, "장치 대기");
        }
    }

    private (bool, string) ChangeLevel()
    {
        StartCoroutine(Transfer());
        return (true, high ? "저수조로 방류 중" : "저수조에서 유입 중");
    }

    private IEnumerator Transfer()
    {
        busy = true;
        floodGate.SetActive(true);
        upperGate.SetActive(!pinned);
        farGate.SetActive(!pinned);
        levelSign.text = high ? "방류 중" : "유입 중";
        float from = high ? Rise : 0;
        for (float t = 0; t < 1; t += Time.deltaTime / 3)
        {
            SetLevel(Mathf.SmoothStep(from, Rise - from, t));
            yield return null;
        }
        high = !high;
        SetLevel(high ? Rise : 0);
        busy = false;
        Refresh();
    }

    private IEnumerator Ride(WorkshopPlayer player, bool up)
    {
        Riding = busy = true;
        float from = up ? 0 : Rise;
        for (float t = 0; t < 1; t += Time.deltaTime / 2.5f)
        {
            SetHeight(cabin, Mathf.SmoothStep(from, Rise - from, t));
            player.RideTo(cabin.position.y);
            yield return null;
        }
        upstairs = up;
        SetHeight(cabin, up ? Rise : 0);
        player.RideTo(cabin.position.y);
        Riding = busy = false;
        Refresh();
    }

    private IEnumerator Sail()
    {
        busy = true;
        cargoSign.text = "화물선 운항 중";
        float a = Dock(berth), b = Dock(berth + 1);
        for (float t = 0; t < 1; t += Time.deltaTime / 4)
        {
            ship.position = new Vector3(0, ship.position.y, Mathf.SmoothStep(a, b, t));
            yield return null;
        }
        berth++;
        ship.position = new Vector3(0, ship.position.y, b);
        busy = false;
        Refresh();
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shaftGate, landingGate, rampGate, floodGate, upperGate, farGate, shutter);
        room.Follow(cabin, ship, pontoon);
    }
}
