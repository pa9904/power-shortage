using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class GeneratorHall : MonoBehaviour
{
    const float H = 4.8f;
    const int Hand = -1, Main = 4;
    static readonly string[] Names = { "급전대", "냉각 펌프", "축 연결대", "기동기", "주 발전기" };
    static readonly string[] Floors = { "하층", "중층", "상층" };
    [SerializeField] Transform[] gates, ports, lamps, routes;
    [SerializeField] Transform bridge, current, carrier, track, lift, cabin, shutter, surface;
    [SerializeField] Transform lowerDoor, upperDoor, pump, shaft, rotor, hatch, outlet;
    enum Motion { Idle, Bridge, Rail, Couple, Ride, Call, Leave, Ascend }
    Motion motion;
    int level, side, dock, target;
    bool cooling, coupled, upstairs;
    Vector3? shaftCenter;
    float vibration;
    float progress, duration;
    WorkshopCell cargo;
    internal bool Moving => motion != Motion.Idle;
    internal FacilityAudio.Drive MotorSound => motion switch
    {
        Motion.Couple => FacilityAudio.Drive.Coupling,
        Motion.Call => FacilityAudio.Drive.MainPower,
        _ => FacilityAudio.Drive.Standard
    };
    internal bool Departing => motion == Motion.Ascend;
    internal const float AscentDuration = 8;
    internal float AscentSeconds => progress * AscentDuration;
    internal Transform Daylight => surface;
    internal Vector3 ExitView => cabin.position + Vector3.up * 1.62f;
    bool Powered => dock == Main && cargo && cargo.transform.parent == ports[Main];
    internal float MainSupply => !Powered ? 0 : motion == Motion.Call ? progress : 1;
    bool Conducts(int station) => level == 0 ? station == 0 : level == 1 ? station == 3 : station == Main;
    bool Live => Conducts(dock);

    internal void Restore()
    {
        level = 2;
        dock = Hand;
        side = 0;
        cooling = coupled = upstairs = false;
        motion = Motion.Idle;
        cargo = null;
        bridge.localPosition = Vector3.up * (2*H);
        lift.localPosition = new Vector3(13.2f,H,-4.4f);
        cabin.localPosition = new Vector3(8.4f,2*H,4.4f);
        shaftCenter ??= rotor.localPosition;
        rotor.localPosition = shaftCenter.Value;
        vibration = 0;
        rotor.localRotation = Quaternion.identity;
        SetTrack(0);
        Refresh();
    }

    void SetTrack(float t)
    {
        var end = new Vector3(8.4f,H+1,-5);
        var start = new Vector3(-8.4f,H*t+1,-5);
        track.localPosition = (start+end)/2;
        track.localRotation = Quaternion.FromToRotation(Vector3.right,end-start);
        track.localScale = new Vector3((end-start).magnitude,.12f,.12f);
    }

    void Refresh()
    {
        bool blocked = motion is Motion.Bridge or Motion.Rail;
        for(int i=0;i<3;i++) gates[i].gameObject.SetActive(blocked || level!=i || Live);
        current.gameObject.SetActive(!blocked && Live);
        bool riding = motion == Motion.Ride;
        lowerDoor.gameObject.SetActive(!coupled || riding || upstairs);
        upperDoor.gameObject.SetActive(riding || !upstairs);
        shutter.gameObject.SetActive(!Powered || Moving);
        surface.gameObject.SetActive(Departing);
        hatch.gameObject.SetActive(false);
        outlet.gameObject.SetActive(!Departing);
        pump.gameObject.SetActive(cooling);
        shaft.gameObject.SetActive(coupled);
        for(int i=0;i<routes.Length;i++) routes[i].gameObject.SetActive((i>=2)==coupled);
        for(int i=0;i<lamps.Length;i++) lamps[i].gameObject.SetActive(Powered && (motion!=Motion.Call || progress*5>i));
    }

    void Begin(Motion next,float seconds)
    {
        motion = next;
        duration = seconds;
        progress = 0;
        Refresh();
    }

    // Each rail control encodes its local station and the other end.
    string Route(int code)
    {
        int here=code/10, there=code%10;
        if(dock==here || dock==there)
        {
            int arrival=dock==here?there:here;
            string move=dock==here ? Names[there]+"로 보내기" : Names[there]+"에서 부르기";
            return move+(Conducts(arrival)?" · 송전 시작":Live?" · 보행 가능":"");
        }
        return Names[there]+" 연결 · 셀 없음";
    }

    internal string Prompt(WorkshopDevice d) => Moving ? "작동 중" : d.Command switch
    {
        Action.GeneratorRoute => Route(d.Tile),
        Action.GeneratorDock when d.Tile==Main => Powered ? "셀 회수 · 본선 차단" : "본선 송전 · 지상행 호출",
        Action.GeneratorDock => dock==d.Tile ? "셀 회수" : Conducts(d.Tile) ? "셀 장착 · 보행 차단" : "셀 장착 · "+Names[d.Tile],
        Action.GeneratorStart => d.Tile==1 ? "냉각 펌프 가동" : "주축 연결",
        Action.GeneratorLift => upstairs ? "기동기로 하강" : "송전탑으로 상승",
        _ => "지상으로 출발"
    };

    internal (bool,string) Use(Action a,int tile,WorkshopPlayer player,WorkshopCell cell,Transform hand)
    {
        var pos = transform.InverseTransformPoint(player.transform.position);
        // Never let the player close the gates on themselves from the bridge.
        if(Mathf.Abs(pos.x)<6.55f) return (false,"발판 안쪽에서 조작하세요.");
        switch(a)
        {
            case Action.GeneratorDock:
                if(dock==tile)
                {
                    cell.Attach(hand);
                    dock=Hand;
                    if(tile==Main) Begin(Motion.Leave,2);
                    else Refresh();
                    return (true,tile==Main?"본선 차단 · 지상행 복귀":"셀 회수");
                }
                if(cell.transform.parent!=hand && dock==Hand) return (false,"전력 셀을 회수하세요.");
                if(dock!=Hand) return (false,"셀 위치 · "+Names[dock]);
                if(tile==Main && (!coupled || level!=2)) return (false,"상층 송전로를 연결하세요.");
                cargo=cell;
                dock=tile;
                cell.Attach(ports[tile]);
                if(tile==Main) Begin(Motion.Call,3);
                else Refresh();
                return (true,Live?"통전 중 · 다리 보행 차단":"셀 장착 · 연결된 레일을 선택하세요.");
            case Action.GeneratorRoute:
                int from=tile/10, to=tile%10;
                if(dock!=from && dock!=to) return (false,Route(tile));
                target = dock==from ? to : from;
                carrier.position=ports[dock].position;
                cell.Attach(carrier);
                Begin(Motion.Rail,1.6f);
                return (true,Names[target]+"로 이송 중");
            case Action.GeneratorStart:
                if(tile==1)
                {
                    if(cooling) return (false,"냉각 유지 중");
                    if(level!=0 || dock!=0) return (false,"하층 다리를 통해 급전대에서 전력을 보내세요.");
                    cooling=true;
                    Refresh();
                    return (true,"냉각 유지 · 셀을 회수해 중층 기동기로 가세요.");
                }
                if(!cooling || coupled) return (false,coupled?"주축 연결 완료":"냉각 펌프를 먼저 가동하세요.");
                if(level!=1 || dock!=3) return (false,"중층 다리를 통해 기동기에서 전력을 보내세요.");
                Begin(Motion.Couple,1.7f);
                return (true,"주축 연결 · 기동기 레일 상승 중");
            case Action.GeneratorLift:
                if(!coupled || pos.z>-2.85f || Mathf.Abs(pos.x-13.2f)>1.8f)
                    return (false,"주축 연결 후 승강기에 탑승하세요.");
                Begin(Motion.Ride,1.7f);
                return (true,upstairs?"중층 기동기로 이동":"상층 송전탑으로 이동");
            case Action.Surface:
                if(!Powered || !coupled || level!=2 || pos.z<2.9f || Mathf.Abs(pos.x+8.4f)>1.8f)
                    return (false,"본선 송전 후 객실 안으로 들어가세요.");
                Begin(Motion.Ascend,AscentDuration);
                hatch.gameObject.SetActive(true);
                return (true,"시설 전력 복구 · 지상으로 이동 중");
        }
        return (false,"");
    }

    void Observe(Vector3 p)
    {
        float dz=p.z-8.4f;
        if(Mathf.Abs(Mathf.Abs(p.x)-8.4f)>2.4f || Mathf.Abs(dz)>6 || p.y>H+.3f)
        {
            side=0;
            return;
        }
        if(Mathf.Abs(dz)<.75f) return;
        int previous=side;
        side=dz>0?1:-1;
        if(previous==0 || previous==side || dock!=Hand) return;
        target=(level+side+3)%3;
        Begin(Motion.Bridge,.85f*Mathf.Abs(target-level));
    }

    internal bool Tick(float dt,WorkshopPlayer player,FacilityAudio sounds=null)
    {
        if (coupled)
        {
            rotor.Rotate(0,0,(Powered?150:45)*dt);
            vibration = (vibration + dt*(Powered ? 41 : 22)) % (Mathf.PI*2);
            var wobble = new Vector3(Mathf.Sin(vibration),Mathf.Cos(vibration),0);
            rotor.localPosition = shaftCenter.Value + wobble*(Powered ? .013f : .006f);
        }
        if(!Moving) Observe(transform.InverseTransformPoint(player.transform.position));
        if(!Moving) return false;
        if(progress==0 && dt>0 && motion is (Motion.Ride or Motion.Ascend or Motion.Bridge))
            sounds?.CloseDoor();
        progress=Mathf.Min(1,progress+dt/duration);
        float t=Mathf.SmoothStep(0,1,progress);
        switch(motion)
        {
            case Motion.Bridge:
                bridge.localPosition=Vector3.up*(H*Mathf.Lerp(level,target,t));
                break;
            case Motion.Rail:
                float z = dock+target==1 ? -3 : dock+target==3 && (dock==1 || target==1) ? -4 : -5;
                var a=ports[dock].localPosition;
                var b=ports[target].localPosition;
                var u=new Vector3(a.x,a.y,z);
                var v=new Vector3(b.x,b.y,z);
                carrier.localPosition=t<.15f ? Vector3.Lerp(a,u,t/.15f) :
                    t>.85f ? Vector3.Lerp(v,b,(t-.85f)/.15f) : Vector3.Lerp(u,v,(t-.15f)/.7f);
                break;
            case Motion.Couple: SetTrack(t); break;
            case Motion.Ride:
                lift.localPosition=new Vector3(13.2f,H*(1+(upstairs?1-t:t)),-4.4f);
                player.RideTo(lift.position.y);
                break;
            case Motion.Call:
            case Motion.Leave:
                cabin.localPosition=new Vector3(8.4f*Mathf.Lerp(1,-1,motion==Motion.Call?t:1-t),2*H,4.4f);
                for(int i=0;i<lamps.Length;i++) lamps[i].gameObject.SetActive(Powered && progress*5>i);
                break;
            case Motion.Ascend:
                cabin.localPosition=new Vector3(-8.4f,2*H+14*Mathf.SmoothStep(0,1,AscentSeconds/3.2f),4.4f);
                player.RideTo(cabin.position.y);
                hatch.localPosition=Vector3.up*(3.4f*Mathf.SmoothStep(0,1,(AscentSeconds-3.25f)/.9f));
                break;
        }
        if(progress<1) return false;
        if(Departing) return Powered;
        if(motion==Motion.Bridge) level=target;
        if(motion==Motion.Rail) { dock=target; cargo.Attach(ports[dock]); }
        if(motion==Motion.Couple) coupled=true;
        if(motion==Motion.Ride) upstairs=!upstairs;
        motion=Motion.Idle;
        Refresh();
        sounds?.OpenDoor();
        return false;
    }

    internal void DrawHud()
    {
        float x=FacilityHud.Width-306;
        FacilityHud.Plate(new Rect(x,44,290,191));
        GUI.Label(new Rect(x+12,51,270,23),Powered?"본선 송전 정상":coupled?"주축 연결 · 상층 송전":cooling?"냉각 유지 · 주축 연결":"하층 냉각 펌프 가동");
        for(int i=0;i<3;i++)
        {
            string span=motion==Motion.Bridge ? (target==i?"이동 중":"") :
                level!=i?"······":motion==Motion.Rail?"잠김":Live?(i==1?"← 송전":"송전 →"):"━ 보행 ━";
            float y=78+23*(2-i);
            GUI.Label(new Rect(x+12,y,92,23),i==2?"주 발전기":Names[i*2]);
            GUI.Label(new Rect(x+108,y,92,23),span);
            GUI.Label(new Rect(x+208,y,82,23),i==2?"송전탑":Names[i*2+1]);
        }
        GUI.Label(new Rect(x+12,151,270,23),motion==Motion.Rail?"이송 → "+Names[target]:dock==Hand?"승강교 · "+Floors[motion==Motion.Bridge?target:level]:"셀 위치 · "+Names[dock]);
        GUI.Label(new Rect(x+12,201,274,23),!cooling?"급전대 → 냉각 펌프":!coupled?"기동기 → 축 연결대":"주 발전기 → 송전탑");
        GUI.Label(new Rect(x+12,176,274,23),Powered?"지상행 승강기 탑승":dock!=Hand?"빈손 · 고리 통과 시 높이 유지":
            side==0?"고리 상승   하층 → 중층 → 상층 → 하층":"통과 시 "+Floors[level]+" → "+Floors[(level-side+3)%3]);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(lowerDoor.gameObject, upperDoor.gameObject, shutter.gameObject);
        room.Follow(bridge, carrier, lift, cabin, hatch, rotor);
        foreach (var gate in gates) room.Gate(gate.gameObject);
    }
}
