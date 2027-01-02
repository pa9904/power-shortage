using UnityEngine;
using H = FacilityHud;

public sealed partial class WorkshopStage
{
    private const float IntroLength = 4.6f;
    private static readonly int Blackout = Shader.PropertyToID("_WorkshopBlackout");
    internal bool InSequence { get; private set; }
    private bool opening;
    private float elapsed;
    private Vector3 eye, grip;
    private Quaternion aim;
    private Material dawn;

    private static float Ease(float t, float from, float to) =>
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));

    private void StartSequence(bool intro)
    {
        InSequence = true;
        opening = intro;
        elapsed = 0;
        var view = hand.parent;
        eye = view.localPosition;
        aim = view.localRotation;
        grip = hand.localPosition;
        if (intro) TickOpening(0);
        else
        {
            if (!dawn)
            {
                var sky = GameObject.CreatePrimitive(PrimitiveType.Quad);
                sky.name = "Dawn skyline";
                sky.GetComponent<Collider>().enabled = false;
                sky.transform.SetParent(generator.Daylight,false);
                sky.transform.localPosition = new Vector3(-8.4f,25,52);
                sky.transform.localScale = new Vector3(300,100,1);
                var renderer = sky.GetComponent<MeshRenderer>();
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                dawn = new Material(Resources.Load<Shader>("Facility/Surfaces/Dawn"));
                renderer.sharedMaterial = dawn;
            }
            ShowAscent(0);
        }
    }

    private void EndSequence()
    {
        if (!InSequence) return;
        InSequence = false;
        Shader.SetGlobalFloat(Blackout,0);
        if (!hand) return;
        hand.parent.SetLocalPositionAndRotation(eye,aim);
        hand.localPosition = grip;
    }

    private void TickOpening(float dt)
    {
        float t = elapsed + dt;
        if (t >= IntroLength) { EndSequence(); return; }
        if (elapsed < .55f && t >= .55f) sounds?.Insert();
        if (elapsed < 2 && t >= 2) sounds?.Switch();
        elapsed = t;
        float lift = Ease(t,.2f,1.35f);
        float settle = Ease(t,1.8f,4.3f);
        hand.localPosition = Vector3.Lerp(new Vector3(-.09f,Mathf.Lerp(-.66f,.035f,lift),.77f),grip,settle);
        hand.parent.localRotation = aim * Quaternion.Euler(17*(1-settle),0,0);
        Shader.SetGlobalFloat(Blackout,1-Ease(t,2,3.85f));
    }

    private void ShowAscent(float t)
    {
        if (elapsed < 3.25f && t >= 3.25f) sounds?.OpenDoor();
        if (elapsed < 4.75f && t >= 4.75f) sounds?.Switch();
        elapsed = t;
        var view = hand.parent;
        float center = Ease(t,0,1.6f);
        float walk = Ease(t,3.9f,7.6f);
        // Keep the character in the lift. Only the camera crosses the open hatch.
        view.position = Vector3.Lerp(view.parent.TransformPoint(eye),generator.ExitView,center)
            + Vector3.forward * (walk*4.8f);
        view.rotation = Quaternion.Slerp(view.parent.rotation * aim,Quaternion.Euler(-6*walk,0,0),center);
        dawn.SetFloat("_Supply",Ease(t,4.25f,6.9f));
    }

    private void DrawSequence()
    {
        float t = elapsed;
        float w=H.Width, h=H.Height;
        float fade = opening ? 1-Ease(t,0,1) : Ease(t,7.35f,GeneratorHall.AscentDuration);
        float opacity = opening ? 1-Ease(t,3.65f,IntroLength) : Ease(t,0,.55f);
        float bar = h*.075f*opacity;
        H.Block(new Rect(0,0,w,bar),Ink);
        H.Block(new Rect(0,h-bar,w,bar),Ink);
        H.Block(new Rect(0,0,w,h),new Color(.02f,.05f,.08f,fade));
        float reveal = opening ? Ease(t,.45f,1.35f) : Ease(t,.25f,1);
        bool outside = !opening && t>4;
        if (!opening) reveal *= 1-Ease(t,3.1f,4)+Ease(t,4,4.8f);
        var accent = outside ? Mint : Gold;
        string title = opening ? "전력 부족" : outside ? "지상 도착" : "본선 송전 완료";
        string detail = opening ? "01   /   중앙 정비동" : outside ? "전 구역 전력 복구" : "비상 승강기   /   상승 중";
        float y=h-bar-125+12*(1-reveal);
        var old=GUI.color;
        GUI.color=new Color(1,1,1,opacity*reveal*(1-fade));
        H.Block(new Rect(40,y,314,100),H.Glass,5);
        H.Block(new Rect(40,y+12,4,76),accent);
        H.Text(new Rect(62,y+9,284,29),detail,16,accent,true);
        H.Text(new Rect(60,y+35,284,55),title,33,Light,true);
        if (!opening && !outside)
        {
            float level=Ease(t,0,3.2f);
            for (int i=0;i<14;i++)
                H.Block(new Rect(62+19*i,y+89,16,4),i<level*14 ? Mint : Slate,1);
        }
        GUI.color=new Color(1,1,1,opacity*(1-fade));
        H.Key(new Rect(w-190,h-bar/2-13,70,26),"Space");
        H.Text(new Rect(w-108,h-bar/2-16,104,32),"건너뛰기",15,Light);
        GUI.color=old;
    }
}
