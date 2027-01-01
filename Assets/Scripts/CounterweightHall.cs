using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class CounterweightHall : MonoBehaviour
{
    internal const string Hint = "균형 승강실 · A 리프트에 올라 셀을 꽂으세요. A가 오르면 B가 내려옵니다.";
    public const float Low = TransferYard.Deck, Middle = Low + 4, High = Middle + 4;
    [SerializeField] private Transform liftA, liftB, mountA, mountB, shutterMount;
    [SerializeField] private GameObject shutter, bypass, brakeLamp, returnLamp;
    [SerializeField] private GameObject lowerGuard, upperGuard, middleA, middleB;
    private bool level, latched, bypassOpen, doorPowered;
    internal bool Moving { get; private set; }
    internal bool Delivered { get; private set; }

    internal void Restore(bool completed)
    {
        StopAllCoroutines();
        Moving = level = latched = doorPowered = false;
        Delivered = bypassOpen = completed;
        Position(0);
        Refresh();
    }

    private static bool Aboard(WorkshopPlayer player, Transform deck)
    {
        Vector3 offset = player.transform.position - deck.position;
        return Mathf.Abs(offset.x) < 2.65f && Mathf.Abs(offset.z) < 2.65f && Mathf.Abs(offset.y) < .35f;
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "정차 후 조작하세요.");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.BalanceLiftA:
                if (!Aboard(player, liftA)) return (false, "A 리프트 안에서 조작하세요.");
                if (holder == mountA)
                {
                    cell.Attach(hand);
                    if (latched) return (true, "A 고정 유지. 중간층 셔터에 전력을 공급하세요.");
                    StartCoroutine(Ride(player, false, true));
                    return (true, "고정되지 않은 리프트가 내려갑니다. 중간층에서 브레이크를 잠그세요.");
                }
                if (holder != hand || level || Delivered) return (false, "A 리프트는 이미 정차했습니다.");
                cell.Attach(mountA);
                StartCoroutine(Ride(player, true, true));
                return (true, "중간층 도착 후 A 브레이크를 잠그고 셀을 회수하세요.");

            case Action.BalanceBrake:
                if (!level || latched || holder != mountA)
                    return (false, latched ? "A 브레이크가 잠겨 있습니다." : "A 리프트에 전력이 필요합니다.");
                latched = true;
                Refresh();
                return (true, "A 고정 완료. 리프트로 돌아가 셀을 회수하세요.");

            case Action.BalanceShutter:
                if (holder == shutterMount)
                {
                    cell.Attach(hand);
                    doorPowered = false;
                    Refresh();
                    return (true, bypassOpen ? "복귀로를 통해 B 리프트로 가세요." : "전원 차단. 다른 통로를 먼저 확보하세요.");
                }
                if (holder != hand || !latched) return (false, "A 리프트에서 셀을 회수하세요.");
                cell.Attach(shutterMount);
                doorPowered = true;
                Refresh();
                return (true, "셔터 개방. 건너편에서 셀을 회수할 길을 찾으세요.");

            case Action.BalanceBypass:
                if (!doorPowered || bypassOpen) return (false, bypassOpen ? "복귀로가 열려 있습니다." : "셔터에 전력이 필요합니다.");
                bypassOpen = true;
                Refresh();
                return (true, "복귀로 고정. 셔터에서 셀을 빼고 이 길로 돌아오세요.");

            case Action.BalanceLiftB:
                if (!Aboard(player, liftB)) return (false, "B 리프트에 올라타세요.");
                if (Delivered && holder == mountB)
                {
                    cell.Attach(hand);
                    return (true, "셀 회수 완료. 상층 자력 하역실 입구로 가세요.");
                }
                if (!latched || !bypassOpen || holder != hand)
                    return (false, "복귀로를 열고 셔터의 셀을 가져오세요.");
                cell.Attach(mountB);
                latched = false;
                StartCoroutine(Ride(player, false, false));
                return (true, "A 브레이크 해제. B가 상층에 정차하면 셀을 회수하세요.");
            default:
                return (false, "");
        }
    }

    private IEnumerator Ride(WorkshopPlayer player, bool toMiddle, bool onA)
    {
        Moving = true;
        Refresh();
        Transform deck = onA ? liftA : liftB;
        for (float t = 0; t < 1; t += Time.deltaTime / 2.4f)
        {
            Position(Mathf.SmoothStep(toMiddle ? 0 : 1, toMiddle ? 1 : 0, t));
            player.RideTo(deck.position.y);
            yield return null;
        }
        Position(toMiddle ? 1 : 0);
        player.RideTo(deck.position.y);
        level = toMiddle;
        Delivered = !onA;
        Moving = false;
        Refresh();
    }

    private void Position(float progress)
    {
        liftA.position = new Vector3(-4, Low + 4 * progress, 446);
        liftB.position = new Vector3(4, High - 4 * progress, 446);
    }

    private void Refresh()
    {
        lowerGuard.SetActive(Moving || level);
        upperGuard.SetActive(Moving || !Delivered);
        middleA.SetActive(Moving || !level);
        middleB.SetActive(Moving || !level);
        brakeLamp.SetActive(latched);
        returnLamp.SetActive(bypassOpen);
        shutter.SetActive(!doorPowered);
        bypass.SetActive(!bypassOpen);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutter, bypass, lowerGuard, upperGuard, middleA, middleB);
        room.Follow(liftA, liftB);
    }
}
