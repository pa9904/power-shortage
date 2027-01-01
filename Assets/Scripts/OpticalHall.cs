using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class OpticalHall : MonoBehaviour
{
    [SerializeField] private Transform lower, upper, sensor, exit, lowMount, highMount;
    [SerializeField] private Transform ceilingRay, straightRay, fallingRay, exitRay, lowMiss, highMiss;
    [SerializeField] private Transform lit, signal, lowHold, highHold, lowPower, highPower;
    private int socket;
    private bool a, b, up;
    private bool oldA, oldB, oldUp;
    private float elapsed;
    private const float Duration = 1.15f;
    internal bool Moving => elapsed < Duration;
    internal bool Ready => !Moving && !a && !b;
    private bool LowLit => a && !up;
    private bool HighLit => !a && b && up;
    private string Source => socket < 0 ? "셀 소지 중" : socket == 0 ? "하층에 셀 장착" : "상층에 셀 장착";
    internal string Status => Source + (Moving ? "   ·   장치 이동 중" :
        (up ? "   ·   수광기 위" : "   ·   수광기 아래")) + "\n" +
        (Moving ? "광축 조정 중" : Ready ? "출구 신호 연결" :
        LowLit ? "빛으로 하층 문 유지" : HighLit ? "빛으로 상층 문 유지" : "출구 신호 끊김");

    internal void Restore()
    {
        socket = -1;
        a = b = oldA = oldB = false;
        oldUp = up = true;
        elapsed = Duration;
        Draw();
    }

    internal string Prompt(WorkshopDevice device)
    {
        if (Moving) return "광축 조정 중";
        if (device.Command == Action.OpticalWinch) return up ? "수광기 내리기" : "수광기 올리기";
        if (device.Command != Action.OpticalSocket) return device.Label;
        if (socket < 0) return "셀 장착";
        if (socket != device.Tile) return Source;
        return (socket == 0 ? LowLit : HighLit) ? "셀 회수 · 빛 유지" : "셀 회수 · 문 닫힘";
    }

    internal (bool accepted, string message) Use(Action action, int tile, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "광축 조정 중");
        oldA = a;
        oldB = b;
        oldUp = up;
        if (action == Action.OpticalWinch) up = !up;
        else
        {
            if (socket >= 0 && socket != tile) return (false, Source);
            socket = socket < 0 ? tile : -1;
            cell.Attach(socket < 0 ? hand : socket == 0 ? lowMount : highMount);
        }

        // A closed mirror deflects the beam. Light can only retain an already open shutter.
        a = socket == 0 || (oldA && !up);
        b = socket == 1 || (oldB && up && !a);
        elapsed = a != oldA || b != oldB || up != oldUp ? 0 : Duration;
        Draw();
        return (true, !a && !b ? "거울 복귀 · 출구 신호 복구" :
            LowLit ? "하층 수광기 연결 · 빛으로 문 유지" :
            HighLit ? "상층 수광기 연결 · 빛으로 문 유지" : "출구 신호가 끊겼습니다.");
    }

    internal void Tick(float dt)
    {
        if (!Moving) return;
        elapsed = Mathf.Min(Duration, elapsed + dt);
        Draw();
    }

    private void Draw()
    {
        float t = elapsed / Duration;
        float Shift(bool before, bool after, float progress) =>
            Mathf.SmoothStep(before ? 1 : 0, after ? 1 : 0, Mathf.Clamp01(progress));
        float slide = up == oldUp ? t : (t - .45f) / .55f;
        float x = Shift(oldA, a, slide), y = Shift(oldB, b, slide);
        lower.localPosition = Vector3.forward * (6 * x);
        upper.localPosition = Vector3.forward * (6 * y);
        float travel = Shift(oldUp, up, t / .45f);
        sensor.localPosition = Vector3.Lerp(new Vector3(8,1.5f,0), new Vector3(10,5,0), travel);
        sensor.localRotation = Quaternion.Euler(0,0,-90 * travel);
        float opening = Shift(!oldA && !oldB, !a && !b, a || b ? t * 2 : (t - .7f) / .3f);
        exit.localPosition = Vector3.up * (opening * 3.2f);

        bool horizontal = x > .08f;
        bool vertical = !horizontal && y > .08f;
        ceilingRay.gameObject.SetActive(!horizontal);
        straightRay.gameObject.SetActive(horizontal);
        fallingRay.gameObject.SetActive(vertical);
        lowMiss.gameObject.SetActive(horizontal && travel > .01f);
        highMiss.gameObject.SetActive(vertical && travel < .99f);
        exitRay.gameObject.SetActive(Ready);
        signal.gameObject.SetActive(Ready);
        lit.gameObject.SetActive(!Moving && (LowLit || HighLit));
        lowHold.gameObject.SetActive(!Moving && LowLit);
        highHold.gameObject.SetActive(!Moving && HighLit);
        lowPower.gameObject.SetActive(socket == 0);
        highPower.gameObject.SetActive(socket == 1);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Follow(lower, upper, sensor, exit);
    }
}
