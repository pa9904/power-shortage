using System.Collections;
using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class CargoPress : MonoBehaviour
{
    internal const string Hint = "화물 압축실 · 전원을 빼면 압축기가 내려옵니다. 받침으로 쓸 화물대를 찾으세요.";
    public const float Height = MagneticDock.Height;
    public const float Clearance = 2.55f;
    public static float StopZ(int stop) => 504 + stop * 6;

    [SerializeField] private Transform pressA, pressB, cart, entry, middle, exit, brake;
    [SerializeField] private GameObject serviceGate, stopBar, shutter, guardA, guardB;
    private int stop;
    private Transform source;
    private bool moving, released;
    internal bool Clear => stop == 4 && !moving && !source;

    internal void Restore(bool complete)
    {
        StopAllCoroutines();
        moving = false;
        source = null;
        stop = complete ? 4 : 0;
        released = complete;
        Position();
        Refresh();
    }

    private float Gap(int support) => source ? 3.6f : stop == support ? Clearance : 0;
    private void Position()
    {
        cart.position = new Vector3(-3, Height, StopZ(stop));
        pressA.position = new Vector3(0, Height + Gap(1), StopZ(1));
        pressB.position = new Vector3(0, Height + Gap(3), StopZ(3));
    }

    private void Refresh()
    {
        serviceGate.SetActive(stop != 2 && !released);
        stopBar.SetActive(!released);
        shutter.SetActive(stop != 4);
        guardA.SetActive(source != null);
        guardB.SetActive(source != null);
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (moving) return (false, "장치가 멈춘 뒤 조작하세요.");
        if (action == Action.PressBrake)
        {
            if (released) return (false, "잠금이 풀렸습니다. 중앙 전원으로 화물대를 B까지 보내세요.");
            if (stop != 2 || cell.transform.parent != hand)
                return (false, "중앙 전원에서 셀을 회수해 잠금 장치에 꽂으세요.");
            cell.Attach(brake);
            StartCoroutine(Unlock(cell, hand));
            return (true, "잠금 해제 중 · 셀이 자동 반환됩니다. 중앙 전원으로 돌아가세요.");
        }
        if (action == Action.PressAdvance)
        {
            if (!source) return (false, "압축기에 전력을 공급해야 화물대를 움직일 수 있습니다.");
            if (stop == 2 && !released) return (false, "선로가 잠겼습니다. 열린 점검실에 셀을 가져가세요.");
            // Each station feeds only its own section of the rail.
            Transform required = stop == 0 ? entry : stop == 3 ? exit : middle;
            if (source != required || stop == 4) return (false, "이 구간의 이송이 끝났습니다. 전력 셀을 회수하세요.");
            StartCoroutine(Shift(true));
            return (true, stop switch
            {
                2 => "점검실이 열립니다. 전력 셀로 선로 잠금을 해제하세요.",
                4 => "출구 셔터가 열립니다. 셀을 회수하세요.",
                _ => "화물대가 압축기 아래에 들어갑니다. 전원을 빼고 통과해 보세요."
            });
        }

        Transform socket = action == Action.PressEntry ? entry : action == Action.PressMiddle ? middle : exit;
        if (source == socket)
        {
            cell.Attach(hand);
            source = null;
            StartCoroutine(Shift(false));
            return (true, stop switch
            {
                1 => "A 통로가 받쳐졌습니다. 중앙 이송대로 가세요.",
                2 => "점검실에서 선로 잠금을 확인하세요.",
                3 => "B 통로가 받쳐졌습니다. 출구 쪽에서 화물대를 당기세요.",
                4 => "셀 회수 완료. 물류동 배수실로 가세요.",
                _ => "받침이 없어 압축기가 닫혔습니다."
            });
        }
        if (cell.transform.parent != hand) return (false, "전원을 공급한 곳에서 셀을 회수하세요.");
        if (stop == 4 || socket != (stop == 0 ? entry : stop == 3 ? exit : middle))
            return (false, "화물대 진행 방향의 다음 전원으로 이동하세요.");
        source = socket;
        cell.Attach(socket);
        StartCoroutine(Shift(false));
        return (true, "압축기 상승 중 · 초록색 이송 레버로 화물대를 옮기세요.");
    }

    private IEnumerator Unlock(WorkshopCell cell, Transform hand)
    {
        moving = true;
        yield return new WaitForSeconds(.75f);
        released = true;
        Refresh();
        cell.Attach(hand);
        moving = false;
    }

    private IEnumerator Shift(bool advance)
    {
        moving = true;
        guardA.SetActive(true);
        guardB.SetActive(true);
        if (advance) stop++;
        var a = pressA.position;
        var b = pressB.position;
        var c = cart.position;
        float duration = advance ? 1.65f : .95f;
        for (float t = 0; t < 1; t += Time.deltaTime / duration)
        {
            float u = Mathf.SmoothStep(0, 1, t);
            pressA.position = new Vector3(0, Mathf.Lerp(a.y, Height + Gap(1), u), a.z);
            pressB.position = new Vector3(0, Mathf.Lerp(b.y, Height + Gap(3), u), b.z);
            cart.position = new Vector3(c.x, c.y, Mathf.Lerp(c.z, StopZ(stop), u));
            yield return null;
        }
        Position();
        Refresh();
        moving = false;
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(guardA, guardB, serviceGate, shutter, stopBar);
        room.Follow(pressA, pressB, cart);
    }
}
