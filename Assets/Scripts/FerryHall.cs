using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class FerryHall : MonoBehaviour
{
    public const float Height = DrainHall.Height;
    public static float Berth(int index) => 606 + 16 * index;
    internal const string Hint = "화물 환승실 · 화물선은 다리가 올라가야 지나갑니다. 셀을 싣고 출항시키세요.";

    [SerializeField] private Transform ship, engine, winch;
    [SerializeField] private Transform entryLeft, entryRight, exitLeft, exitRight;
    [SerializeField] private GameObject entryFences, exitFences, gangwayFences, pawl, shutter;
    [SerializeField] private TextMesh indicator;
    private int berth;
    private bool firstUp, lastUp, locked, moving;
    internal bool Delivered { get; private set; }

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        berth = complete ? 2 : 0;
        moving = firstUp = lastUp = locked = false;
        Delivered = complete;
        ship.position = new Vector3(0, Height, Berth(berth));
        Rotate(true, 0);
        Rotate(false, 0);
        Refresh();
    }

    private void Rotate(bool first, float angle)
    {
        (first ? entryLeft : exitLeft).localRotation = Quaternion.Euler(0, 0, angle);
        (first ? entryRight : exitRight).localRotation = Quaternion.Euler(0, 0, -angle);
    }

    private void Refresh()
    {
        entryFences.SetActive(firstUp);
        exitFences.SetActive(lastUp);
        gangwayFences.SetActive(berth != 1);
        pawl.SetActive(locked);
        shutter.SetActive(!Delivered);
        indicator.text = locked ? "고정 중" : lastUp ? "상승 · 고정 가능" : "고정 해제";
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (moving) return (false, "화물선과 다리가 멈춘 뒤 조작하세요.");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.FerryEngine:
                if (holder == engine)
                {
                    cell.Attach(hand);
                    Delivered = berth == 2;
                    Refresh();
                    return (true, Delivered ? "셀 회수 완료. 중앙 물류 통제실이 열렸습니다." :
                        berth == 1 ? "갑판 건너편 경사로 위에 권양기가 있습니다." : "화물선에서 셀을 회수했습니다.");
                }
                if (Delivered) return (false, "중앙 물류 통제실로 이동하세요.");
                if (holder != hand) return (false, "권양기에서 셀을 회수하세요.");
                cell.Attach(engine);
                return (true, "동력 연결 완료. 부두의 출항 레버를 사용하세요.");

            case Action.FerryEntryBridge:
                firstUp = !firstUp;
                StartCoroutine(Tilt(true, firstUp));
                return (true, firstUp ? "입구 다리가 올라갑니다. 출항 레버를 확인하세요." : "입구 다리를 내려 맞은편 부두로 연결합니다.");

            case Action.FerryWinch:
                if (holder == winch)
                {
                    cell.Attach(hand);
                    if (!locked) StartCoroutine(Tilt(false, false));
                    return (true, locked ? "다리가 고정됐습니다. 셀을 화물선에 다시 실으세요." :
                        "다리가 내려갑니다. 전원을 빼기 전에 맞은편 고정쇠를 걸어야 합니다.");
                }
                if (holder != hand) return (false, "갑판에서 셀을 가져오세요.");
                if (locked) return (false, "출구 다리는 이미 고정됐습니다.");
                cell.Attach(winch);
                StartCoroutine(Tilt(false, true));
                return (true, "출구 다리가 올라갑니다. 셀을 빼면 권양기가 풀립니다.");

            case Action.FerryCatch:
                if (!lastUp) return (false, "건너편 권양기로 출구 다리를 먼저 올리세요.");
                if (!locked)
                {
                    locked = true;
                    Refresh();
                    return (true, "고정쇠를 걸었습니다. 이제 권양기에서 셀을 빼도 됩니다.");
                }
                if (berth != 2) return (false, "화물선이 통과하면 고정쇠를 풀 수 있습니다.");
                locked = false;
                StartCoroutine(Tilt(false, false));
                return (true, "출구 다리가 내려갑니다. 건너편 화물선에서 셀을 회수하세요.");

            case Action.FerrySend:
            case Action.FerryForward:
                if (berth != (action == Action.FerrySend ? 0 : 1)) return (false, "이 부두에 화물선이 없습니다.");
                if (holder != engine) return (false, "먼저 화물선에 셀을 실으세요.");
                if (berth == 0 && !firstUp) return (false, "입구 다리가 항로를 막고 있습니다.");
                if (berth == 1 && !locked) return (false, "출구 다리를 올리고 고정해야 합니다. 갑판을 건너 권양기를 확인하세요.");
                StartCoroutine(Sail());
                return (true, berth == 0 ? "중앙 부두로 출항합니다. 다리를 내려 배를 따라가세요." :
                    "마지막 부두로 출항합니다. 통과 후 고정쇠를 푸세요.");
            default:
                return (false, "환승실 장치를 확인하세요.");
        }
    }

    private IEnumerator Tilt(bool first, bool up)
    {
        moving = true;
        (first ? entryFences : exitFences).SetActive(true);
        if (!first) indicator.text = up ? "상승 중" : "하강 중";
        for (float t = 0; t < 1; t += Time.deltaTime / 1.4f)
        {
            Rotate(first, Mathf.SmoothStep(up ? 0 : 90, up ? 90 : 0, t));
            yield return null;
        }
        Rotate(first, up ? 90 : 0);
        if (!first) lastUp = up;
        moving = false;
        Refresh();
    }

    private IEnumerator Sail()
    {
        moving = true;
        gangwayFences.SetActive(true);
        float from = Berth(berth), to = Berth(berth + 1);
        for (float t = 0; t < 1; t += Time.deltaTime / 3.6f)
        {
            ship.position = new Vector3(0, Height, Mathf.SmoothStep(from, to, t));
            yield return null;
        }
        ship.position = new Vector3(0, Height, to);
        berth++;
        moving = false;
        Refresh();
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entryFences, exitFences, gangwayFences, shutter);
        room.Follow(ship, entryLeft, entryRight, exitLeft, exitRight);
    }
}
