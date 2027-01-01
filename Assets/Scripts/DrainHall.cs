using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class DrainHall : MonoBehaviour
{
    public const float Height = CargoPress.Height, Depth = 4;
    internal const string Hint = "물류동 배수실 · 두 수조가 물을 나눠 씁니다. 부교는 수면을 따라 움직입니다.";
    [SerializeField] private Transform waterA, waterB, bridgeA, bridgeB, floatSocket, pumpMount, floatMount;
    [SerializeField] private GameObject fenceA, fenceB, rampGate, pinA, pinB, shutter;
    [SerializeField] private TextMesh gauge;
    private bool fixedA, fixedB, drained, moving, charged;
    internal bool Ready => !moving && !drained && charged && fixedB;

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        fixedA = fixedB = charged = complete;
        drained = moving = false;
        SetLevels(0);
        Refresh();
    }

    // One tank loses exactly the height the other gains.
    private void SetLevels(float fraction)
    {
        float a = Height - fraction * Depth;
        float b = Height - (1 - fraction) * Depth;
        void SetY(Transform item, float y)
        {
            var p = item.position;
            item.position = new Vector3(p.x, y, p.z);
        }
        SetY(waterA, a - .65f);
        SetY(waterB, b - .65f);
        SetY(bridgeA, fixedA ? Height : a);
        SetY(bridgeB, fixedB ? Height : b);
        SetY(floatSocket, a);
    }

    private void Refresh()
    {
        fenceA.SetActive(!fixedA && (moving || drained));
        fenceB.SetActive(!fixedB && (moving || !drained));
        rampGate.SetActive(moving || !drained);
        pinA.SetActive(fixedA);
        pinB.SetActive(fixedB);
        shutter.SetActive(!Ready);
        gauge.text = moving ? (drained ? "입구 수조 → 출구 수조" : "출구 수조 → 입구 수조") :
            drained ? "입구 낮음    출구 높음" : "입구 높음    출구 낮음";
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (moving) return (false, "수위가 안정될 때까지 기다리세요.");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.DrainPump:
                if (holder == pumpMount)
                {
                    cell.Attach(hand);
                    return (true, drained ? "셀을 회수했습니다. 왼쪽 경사로 아래를 확인하세요." : "입구 부교가 떠올랐습니다.");
                }
                if (holder != hand) return (false, "부표에 실은 셀은 중앙에서 회수할 수 있습니다.");
                if (Ready) return (false, "출구가 열려 있습니다.");
                cell.Attach(pumpMount);
                StartCoroutine(Transfer());
                return (true, "펌프 작동 중 · 수위가 바뀌면 여기서 셀을 빼세요.");
            case Action.DrainPinA:
                if (fixedA || drained) return (false, fixedA ? "입구 부교 고정 완료" : "부교를 먼저 띄우세요.");
                fixedA = true;
                Refresh();
                return (true, "입구 부교가 고정됐습니다. 이제 물을 빼도 다리가 내려가지 않습니다.");
            case Action.DrainPinB:
                if (fixedB || !drained) return (false, fixedB ? "출구 부교 고정 완료" : "부교를 먼저 띄우세요.");
                fixedB = true;
                Refresh();
                return (true, "출구 부교 고정 완료. 입구 수조의 부표로 셀을 올려 셔터를 여세요.");
            case Action.DrainFloat:
                if (holder == floatMount)
                {
                    cell.Attach(hand);
                    return (true, drained ? "부표에서 셀을 내렸습니다." : Ready ?
                        "셔터가 고정됐습니다. 셀을 들고 출구 부교를 건너세요." :
                        "셀을 회수했습니다. 다시 배수한 뒤 출구 부교를 고정하세요.");
                }
                if (!drained) return (false, "입구 수조의 물을 빼고 아래에서 셀을 실으세요.");
                if (holder != hand) return (false, "입구 펌프에서 셀을 회수하세요.");
                cell.Attach(floatMount);
                return (true, "부표에 셀을 실었습니다. 위층 중앙의 환수 밸브로 물을 되돌리세요.");
            case Action.DrainReturn:
                if (!drained) return (false, "입구 수조가 가득 찼습니다.");
                if (holder != floatMount) return (false, "입구 부교 아래를 지나 파란 부표에 셀을 실으세요.");
                StartCoroutine(Transfer());
                return (true, fixedB ? "올라온 부표에서 셀을 회수하세요." : "출구 부교가 내려갑니다. 부표에서 셀을 회수하세요.");
            default:
                return (false, "장치를 확인하세요.");
        }
    }

    private IEnumerator Transfer()
    {
        moving = true;
        drained = !drained;
        Refresh();
        for (float t = 0; t < 1; t += Time.deltaTime / 2.6f)
        {
            float f = Mathf.SmoothStep(0, 1, t);
            SetLevels(drained ? f : 1 - f);
            yield return null;
        }
        SetLevels(drained ? 1 : 0);
        charged = !drained && floatMount.childCount > 0;
        moving = false;
        Refresh();
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(rampGate, fenceA, fenceB, shutter);
        room.Follow(bridgeA, bridgeB, floatSocket);
    }
}
