using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class RotorHall : MonoBehaviour
{
    public const float Step = 4.8f, Length = 22, Axis = 6.6f;
    internal const string Hint = "투입구에 셀을 꽂으세요. 오른쪽 위 회수창에서 셀을 되찾아야 합니다.";
    [SerializeField] private Transform drum, cart, mount;
    [SerializeField] private Transform[] lifts;
    [SerializeField] private GameObject[] shutters, lights, liftGates, indicators;
    private static readonly string[] Paths = {
        "투입구 ↔ 발전기 상층", "양쪽 승강장", "터빈 상층 ↔ 발전기 하층", "회수창 ↔ 반출대"
    };
    private static readonly string[] Ends = { "터빈", "발전기" };
    private enum Motion { Idle, Turn, Ride }
    private Motion motion;
    private int pose, side, turn, lift;
    private bool loaded;
    private readonly bool[] high = new bool[2];
    private float elapsed;
    private Vector3 rider;
    internal bool Moving => motion != Motion.Idle;
    internal bool Ready => !loaded && pose == 3;
    private int Next => (pose + turn + 4) % 4;

    // Looking from the turbine. A level passage retains the last powered end.
    private int LowEnd(int angle) => angle == 0 ? 0 : angle == 2 ? 1 : side;
    private static Vector3 Position(float end) =>
        new Vector3(-1.25f, Mathf.Lerp(-Step, Step, end)-1.25f, Length*end);

    internal void Restore()
    {
        motion = Motion.Idle;
        loaded = false;
        pose = side = 0;
        high[0] = false;
        high[1] = true;
        Refresh();
    }

    private void Refresh()
    {
        drum.localRotation = Quaternion.Euler(0,0,-90*pose);
        cart.localPosition = Position(side);
        for (int i=0;i<8;i++)
        {
            bool open = loaded && i%4 == pose && motion != Motion.Turn;
            shutters[i].SetActive(!open);
            lights[i].SetActive(open);
        }
        for (int i=0;i<2;i++)
        {
            bool power = loaded && side==i && motion!=Motion.Turn;
            indicators[i].SetActive(power);
            lifts[i].localPosition = Vector3.up * (high[i] ? Step : 0);
            liftGates[2*i].SetActive(!power || Moving || high[i]);
            liftGates[2*i+1].SetActive(!power || Moving || !high[i]);
        }
    }

    internal string Prompt(WorkshopDevice d)
    {
        if (Moving) return "작동 중";
        if (d.Command == Action.RotorTurn)
        {
            return "회전자 "+(d.Tile*(d.transform.localPosition.z>Length?-1:1)>0?"시계":"반시계")+" 방향으로 회전";
        }
        if (d.Command == Action.RotorPort)
            return pose!=d.Tile || side!=0 ? "셀 미도착" : loaded ? "전력 셀 회수" : Ready ? "회수 완료" : "전력 셀 장착";
        if (d.Command == Action.RotorLift)
            return side!=d.Tile ? "전원 없음" : high[side] ? "중층으로 하강" : "상층으로 상승";
        return d.Label;
    }

    internal (bool,string) Use(Action action,int tile,WorkshopPlayer player,WorkshopCell cell,Transform hand)
    {
        if (Moving || Ready) return (false,Ready?"출구 단말을 누르세요.":"장치가 움직이고 있습니다.");
        var p=transform.InverseTransformPoint(player.transform.position);
        if (p.z>-.55f && p.z<Length+.55f) return (false,"안전 발판 안쪽으로 이동하세요.");
        if (action==Action.RotorPort)
        {
            if (pose!=tile || side!=0 || cell.transform.parent!=(loaded?mount:hand))
                return (false,"회수창이 비었습니다. 반출대 너머에서 셀을 터빈 쪽으로 굴리세요.");
            loaded=!loaded;
            cell.Attach(loaded?mount:hand);
            Refresh();
            return (true,Ready?"회수 완료 · 오른쪽 출구로 이동하세요.":loaded?
                "점검로를 건너세요. 셀이 닿은 쪽의 승강기에 전원이 들어옵니다.":Hint);
        }
        if (!loaded) return (false,Hint);
        elapsed=0;
        if (action==Action.RotorTurn)
        {
            turn=tile;
            motion=Motion.Turn;
            Refresh();
            return (true,Next%2==1?"수평에서는 셀이 굴러가지 않습니다.":Ends[LowEnd(Next)]+" 쪽이 낮아집니다.");
        }
        if (side!=tile) return (false,Ends[tile]+" 쪽으로 셀을 굴려 전원을 연결하세요.");
        float x=tile==0?-Step:Step, z=tile==0?-5:Length+5;
        if (Mathf.Abs(p.x-x)>1.21f || Mathf.Abs(p.z-z)>1.21f || Mathf.Abs(p.y-(high[tile]?2:1)*Step)>.25f)
            return (false,"승강기 안쪽 노란 선에 올라서세요.");
        lift=tile;
        rider=p;
        motion=Motion.Ride;
        Refresh();
        return (true,"승강기 이동 중 · 점검로 입구의 불빛을 확인하세요.");
    }

    internal void Tick(float dt,WorkshopPlayer player,FacilityAudio sounds=null)
    {
        if (!Moving) return;
        elapsed+=dt;
        if (motion==Motion.Ride)
        {
            float f=Mathf.SmoothStep(0,1,elapsed/1.8f);
            float height=Step*(high[lift]?1-f:f);
            lifts[lift].localPosition=Vector3.up*height;
            rider.y=Step+height+.04f;
            player.RideTo(transform.TransformPoint(rider));
            if (elapsed<1.8f) return;
            high[lift]=!high[lift];
        }
        else
        {
            float angle=pose+turn*Mathf.SmoothStep(0,1,elapsed/1.4f);
            drum.localRotation=Quaternion.Euler(0,0,-90*angle);
            int end=LowEnd(Next);
            float t=Mathf.Clamp01((elapsed-.45f)/1.85f);
            cart.localPosition=Position(Mathf.Lerp(side,end,t*t));
            if (elapsed<1.4f || (end!=side && t<1)) return;
            side=end;
            pose=Next;
        }
        motion=Motion.Idle;
        Refresh();
        sounds?.OpenDoor();
    }

    internal void DrawHud(WorkshopDevice device)
    {
        int a=device && device.Command==Action.RotorTurn && !Moving ? (pose+device.Tile+4)%4 : -1;
        float left=FacilityHud.Width-306;
        FacilityHud.Plate(new Rect(left,44,290,a>=0?210:139));
        string power=motion==Motion.Turn?"전환 중":loaded?Ends[side]+" 승강기 통전":"승강기 전원 차단";
        GUI.Label(new Rect(left+12,49,272,24),power);
        GUI.Label(new Rect(left+12,103,62,24),"터빈");
        GUI.Label(new Rect(left+232,103,58,24),"발전기");

        void Bar(float x,float y,float w,float h,Color color)
        {
            Color old=GUI.color;
            GUI.color=color;
            GUI.DrawTexture(new Rect(x-w/2,y-h/2,w,h),Texture2D.whiteTexture);
            GUI.color=old;
        }
        void Track(float tilt,Color color)
        {
            Vector2 pivot=new Vector2(left+138,115);
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(-Mathf.Atan2(tilt*54,156)*Mathf.Rad2Deg,pivot);
            Bar(pivot.x,pivot.y,Mathf.Sqrt(156*156+tilt*tilt*54*54),4,color);
            GUI.matrix=matrix;
        }

        float current=drum.up.y;
        for(int i=0;i<2;i++)
        {
            float x=left+60+156*i;
            for(int j=-1;j<=1;j++)Bar(x,115+j*27,14,4,Color.gray);
        }
        Track(current,new Color(.25f,.8f,1));
        if (loaded)
        {
            float t=cart.localPosition.z/Length;
            Bar(left+60+t*156,115+(1-2*t)*27*current,13,13,new Color(1,.76f,.12f));
        }
        GUI.Label(new Rect(left+12,152,270,24),"현재   "+(motion==Motion.Turn?"회전 중":Paths[pose]));
        if (a<0) return;
        float preview=Mathf.Cos(a*Mathf.PI/2);
        var green=new Color(.38f,1,.7f);
        Track(preview,green);
        int dest=LowEnd(a);
        Bar(left+60+156*dest,115+(1-2*dest)*27*preview-10,9,9,green);
        var before=GUI.contentColor;
        GUI.contentColor=green;
        GUI.Label(new Rect(left+12,184,270,24),"다음   "+Paths[a]);
        GUI.Label(new Rect(left+12,214,270,24),a%2==1?"수평 · 셀 위치 유지":Ends[dest]+" 쪽 내리막");
        GUI.contentColor=before;
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutters);
        room.Gate(liftGates);
        room.Follow(drum, cart);
        room.Follow(lifts);
    }
}
