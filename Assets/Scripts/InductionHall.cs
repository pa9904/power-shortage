using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class InductionHall : MonoBehaviour
{
    public const float Rise = 4.8f, CoilZ = 8.4f;
    internal const string Hint = "셀을 들고 구리 고리를 지나면 승강교가 움직입니다.";
    static readonly string[] Floors = { "하층", "중층", "상층" };
    [SerializeField] Transform bridge, cart, mount, sender, receiver;
    [SerializeField] Transform[] gates;
    enum Motion { Idle, Lift, Send, Recall, Return }
    Motion motion;
    int level, target, side;
    float progress;
    bool delivered;
    Transform playerHand;
    WorkshopCell cargo;
    internal bool Moving => motion != Motion.Idle;
    internal int Level => level;

    internal void Restore()
    {
        motion = Motion.Idle;
        side = level = target = 0;
        delivered = false;
        cart.position = sender.position;
        bridge.localPosition = Vector3.zero;
        UpdateGates();
    }

    void UpdateGates()
    {
        for (int i = 0; i < gates.Length; i++)
            gates[i].gameObject.SetActive(motion == Motion.Lift || level != i);
    }

    internal string Prompt(WorkshopDevice device) => Moving ? "작동 중" : device.Command switch
    {
        Action.InductionSend => delivered ? "셀 되감기" : "수신대로 셀 보내기",
        Action.InductionTake => delivered ? "셀 회수" : "수신대 비어 있음",
        _ => "셀 연결 · 출구 열기"
    };

    internal (bool, string) Use(Action action, WorkshopCell cell, Transform hand)
    {
        progress = 0;
        if (action == Action.InductionTake)
        {
            if (!delivered) return (false, "상층 투입대에서 셀을 보내세요.");
            cell.Attach(hand);
            delivered = false;
            motion = Motion.Return;
            return (true, "셀 회수 · 빈 운반대 복귀 중");
        }
        if (delivered)
        {
            motion = Motion.Recall;
            return (true, "투입대로 되감는 중");
        }
        playerHand = hand;
        cargo = cell;
        cell.Attach(mount);
        motion = Motion.Send;
        return (true, "발전기 쪽 중층 수신대로 이송 중");
    }

    void Observe(Vector3 p)
    {
        // Only the two sloping paths pass through coils. Ignore parallel return walks.
        float offset = p.z - CoilZ;
        if (Mathf.Abs(Mathf.Abs(p.x) - 8.4f) > 2.4f || Mathf.Abs(offset) > 6 || p.y < Rise - .3f)
        {
            side = 0;
            return;
        }
        if (Mathf.Abs(offset) < .75f) return;
        int next = offset > 0 ? 1 : -1;
        int previous = side;
        side = next;
        if (previous == 0 || previous == next || delivered) return;
        target = (level + next + 3) % 3;
        progress = 0;
        motion = Motion.Lift;
        UpdateGates();
    }

    internal void Tick(float dt, WorkshopPlayer player, FacilityAudio sounds = null)
    {
        if (!Moving) Observe(transform.InverseTransformPoint(player.transform.position));
        if (!Moving) return;
        float duration = motion == Motion.Lift ? .8f * Mathf.Abs(target - level) :
            motion == Motion.Return ? .65f : 1.45f;
        progress = Mathf.Min(1, progress + dt / duration);
        float t = Mathf.SmoothStep(0, 1, progress);
        if (motion == Motion.Lift)
            bridge.localPosition = Vector3.up * (Rise * Mathf.Lerp(level, target, t));
        else
            cart.position = Vector3.Lerp(sender.position, receiver.position, motion == Motion.Send ? t : 1-t);
        if (progress < 1) return;
        if (motion == Motion.Lift) level = target;
        if (motion == Motion.Send) delivered = true;
        if (motion == Motion.Recall)
        {
            cargo.Attach(playerHand);
            delivered = false;
        }
        motion = Motion.Idle;
        UpdateGates();
        sounds?.OpenDoor();
    }

    internal void DrawHud()
    {
        float x = FacilityHud.Width - 306;
        FacilityHud.Plate(new Rect(x, 44, 290, 132));
        GUI.Label(new Rect(x+12, 50, 260, 25), motion switch
        {
            Motion.Send => "셀 이송 중",
            Motion.Recall => "셀 되감는 중",
            Motion.Return => "빈 운반대 복귀 중",
            Motion.Lift => "승강교 이동 중",
            _ => delivered ? "셀 위치   중층 수신대" : "승강교 · " + Floors[level]
        });
        for (int i = 0; i < 3; i++)
        {
            string span = motion == Motion.Lift ? (target == i ? "  도착 예정  " : "                  ") :
                i == level ? "━━ 승강교 ━━" : "                  ";
            GUI.Label(new Rect(x+12, 75+(2-i)*23, 266, 24), Floors[i]+"    "+
                (i==2?"투입대":i==1?"진입대":"출구    ")+"   "+span+"   "+(i==2?"점검대":i==1?"수신대":"반출대"));
        }
        string hint = motion == Motion.Lift ? "승강교 이동   "+Floors[level]+" → "+Floors[target] :
            delivered ? "빈손 통과 · "+Floors[level]+" 유지" :
            side == 0 ? "고리 상승  하층 → 중층 → 상층 → 하층" :
            (side < 0 ? "올라가면   " : "내려가면   ")+Floors[level]+" → "+Floors[(level-side+3)%3];
        GUI.Label(new Rect(x+12, 146, 265, 25), hint);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Follow(bridge, cart);
        foreach (var gate in gates) room.Gate(gate.gameObject);
    }
}
