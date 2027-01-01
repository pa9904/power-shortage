using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class MainBreakerHall : MonoBehaviour
{
    public const float Rise = 4f;
    internal const string Hint = "전력 셀을 들고 차단기 뒤편 정비문으로 가세요.";
    private const float TravelTime = 2.3f;
    private enum Supply { Hand, Car, Wall }

    [SerializeField] private Transform car, carSocket, wallSocket, blade;
    [SerializeField] private GameObject lowerGate, carGates, middleGates, upperGates;
    [SerializeField] private GameObject exitGate, live, isolated;
    private Supply source;
    private float elapsed;
    private Vector3 rider;
    internal bool Moving { get; private set; }

    internal void Restore()
    {
        Moving = false;
        source = Supply.Hand;
        car.localPosition = Vector3.zero;
        Refresh();
    }

    private void Refresh()
    {
        bool powered = source != Supply.Hand;
        // The same shaft opens front-to-back through the car and sideways over its roof.
        lowerGate.SetActive(Moving || powered);
        carGates.SetActive(Moving || !powered);
        middleGates.SetActive(Moving || powered);
        upperGates.SetActive(Moving || !powered);
        exitGate.SetActive(Moving || powered);
        live.SetActive(Moving || powered);
        isolated.SetActive(!Moving && !powered);
        blade.localRotation = Quaternion.Euler(powered ? 0 : 48, 0, 0);
    }

    internal void Tick(float dt, WorkshopPlayer player)
    {
        if (!Moving) return;
        elapsed = Mathf.Min(TravelTime, elapsed + dt);
        float t = Mathf.SmoothStep(0, 1, elapsed / TravelTime);
        car.localPosition = Vector3.up * (Rise * (source == Supply.Hand ? 1 - t : t));
        if (source == Supply.Car) player.RideTo(car.position + rider);
        if (elapsed < TravelTime) return;
        Moving = false;
        Refresh();
    }

    private Vector3 Position(WorkshopPlayer player) => player.transform.position - transform.position;
    private static bool OnLanding(Vector3 p) =>
        Mathf.Abs(p.y - Rise) < .25f && p.z >= 3.55f && Mathf.Abs(p.x) < 3;

    internal bool CanExit(WorkshopPlayer player)
    {
        var p = Position(player);
        return !Moving && source == Supply.Hand && Mathf.Abs(p.y - Rise) < .25f &&
            p.x > wallSocket.localPosition.x && p.z < -3;
    }

    internal (bool accepted, string message) Use(Action action, int tile, WorkshopCell cell,
        Transform hand, WorkshopPlayer player)
    {
        if (Moving) return (false, "승강기 이동 중");
        var p = Position(player);
        string message;
        if (action == Action.BreakerCar)
        {
            if (source == Supply.Hand)
            {
                if (Mathf.Abs(p.y) > .25f || Mathf.Abs(p.x) > 2.5f || Mathf.Abs(p.z) > 2.5f)
                    return (false, "객실 안쪽 파란 선에 서세요.");
                rider = player.transform.position - car.position;
                cell.Attach(carSocket);
                source = Supply.Car;
                message = "중층으로 올라갑니다. 셀은 안쪽 승강장에 내린 뒤 꺼낼 수 있습니다.";
            }
            else
            {
                if (source != Supply.Car) return (false, "차단기 벽에서 전력을 공급하고 있습니다.");
                if (!OnLanding(p)) return (false, "안쪽 승강장의 노란 안전선 밖에서 회수하세요.");
                cell.Attach(hand);
                source = Supply.Hand;
                message = "셀 회수 · 승강기 지붕이 중층으로 내려옵니다.";
            }
        }
        else
        {
            bool back = tile == 1;
            float side = p.x - wallSocket.localPosition.x;
            if (Mathf.Abs(p.y - Rise) > .25f || (back ? side < .35f : side > -.35f))
                return (false, "가까운 쪽의 소켓을 사용하세요.");
            if (source == Supply.Wall)
            {
                cell.Attach(hand);
                source = Supply.Hand;
                message = back ? "전력 차단 · 정비문이 열립니다." : "셀 회수 · 지붕이 중층으로 내려옵니다.";
            }
            else
            {
                if (back) return (false, "반대편 투입구가 비어 있습니다.");
                if (source != Supply.Hand) return (false, "셀은 승강기 안에 있습니다.");
                cell.Attach(wallSocket);
                source = Supply.Wall;
                message = "차단기 통전 · 지붕이 상층으로 올라갑니다. 중층 객실 양쪽 문이 열립니다.";
            }
        }
        elapsed = 0;
        Moving = true;
        Refresh();
        return (true, message);
    }

    internal string Prompt(WorkshopDevice device, WorkshopPlayer player)
    {
        if (Moving) return "승강기 이동 중";
        switch (device.Command)
        {
            case Action.BreakerCar:
                if (source == Supply.Wall) return "차단기에서 전력 공급 중";
                if (source == Supply.Hand) return "셀 장착 · 중층으로 올라가기";
                return OnLanding(Position(player)) ? "셀 회수 · 지붕 하강" : "안쪽 승강장에 내려서 회수";
            case Action.BreakerWall:
                if (source == Supply.Wall) return device.Tile == 1 ? "셀 회수 · 정비문 열기" : "셀 회수 · 지붕 하강";
                if (device.Tile == 1) return "반대편 투입구 비어 있음";
                return source == Supply.Hand ? "셀 장착 · 지붕 상승" : "승강기 셀 필요";
            default: return device.Label;
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(lowerGate, middleGates, upperGates, carGates, exitGate);
        room.Follow(car, blade);
    }
}
