using UnityEngine;
using H = FacilityHud;

public sealed partial class WorkshopStage
{
    private float guideTime, resultTime, transitTime;
    private bool rejected;
    private Transform cellHolder;
    private Vector3 cellPosition;
    private string lastMessage, displayMessage;
    private float messageWidth, messageHeight;
    private static readonly Color Coral = new Color32(255,141,115,255);

    private void ResetHud()
    {
        resultTime = transitTime = 0;
        guideTime = 8;
        cellHolder = null;
    }

    private void TickHud(float dt)
    {
        if (OpeningDoor) return;
        guideTime = Mathf.Max(0,guideTime-dt);
        resultTime = Mathf.Max(0,resultTime-dt);

        // A cell can be on a moving platform, in a socket or loose at a receiver.
        // A change of holder alone isn't movement (e.g. inserting it by hand).
        var holder = cell.transform.parent;
        if (!holder || holder!=cellHolder || HasCell) transitTime = 0;
        else if ((cellPosition-cell.transform.position).sqrMagnitude > .000001f) transitTime = .12f;
        else transitTime = Mathf.Max(0,transitTime-dt);
        cellPosition = cell.transform.position;
        cellHolder = holder;
    }

    private void OnGUI()
    {
        GUI.skin.font = WorkshopSign.KoreanFont;
        if (!IsPlaying)
        {
            DrawMenu();
            return;
        }
        if (Event.current.type != EventType.Repaint || OpeningDoor ||
            (checkpoint == Checkpoint.Generator && generator.Departing)) return;

        var previous = GUI.matrix;
        try
        {
            H.Begin();
            if (Driving)
            {
                rail.DrawHud((practiceStart.HasValue ? "연습   " : "") + FormatTime(seconds));
                return;
            }
            DrawHeader();
            DrawMessage();
            H.Controls(false,Sailing,!Sailing && guideTime<=0 && !Input.GetKey(KeyCode.Tab));
            DrawInstruments();
            if (!Riding && !Sailing && Cursor.lockState == CursorLockMode.Locked)
                DrawFocus(player.TargetLabel());
        }
        finally { GUI.matrix = previous; }
    }

    private void DrawHeader()
    {
        bool practice = practiceStart.HasValue;
        var accent = practice ? Mint : Gold;
        string name = ZoneName;
        float w = H.Measure(name,19,true);
        H.Plate(new Rect(16,16,w+(practice ? 192 : 134),44));
        H.Block(new Rect(16,16,102,44),accent,5);
        H.Block(new Rect(110,16,8,44),accent);
        H.Text(new Rect(16,16,102,44),$"{StageNumber}스테이지",16,Ink,true,true);
        H.Text(new Rect(134,15,w+2,44),name,19,Light,true);
        if (practice)
        {
            H.Block(new Rect(147+w,25,48,26),Slate,3);
            H.Text(new Rect(147+w,25,48,26),"연습",14,Mint,true,true);
        }

        float x = H.Width-306;
        H.Plate(new Rect(x,16,290,44));
        bool loose = !cell.transform.parent;
        bool moving = destination || transitTime>0;
        string state = HasCell ? "셀 소지 중" : loose ? "셀 회수 대기" : moving ? "셀 이송 중" : "셀 연결됨";
        Color charge = HasCell ? Gold : loose ? Light : Mint;
        H.Block(new Rect(x+14,30,25,16),charge,2);
        H.Block(new Rect(x+39,34,3,8),charge,1);
        H.Block(new Rect(x+16,32,21,12),Ink);
        for (int i=0;i<3;i++)
        {
            bool lit = HasCell || (!loose && (!moving || i==(int)(Time.time*5)%3));
            H.Block(new Rect(x+18+i*6,34,5,8),lit ? charge : Slate);
        }
        H.Text(new Rect(x+52,16,96,44),state,15,charge,true);
        H.Block(new Rect(x+147,26,1,24),H.Edge);
        // Clock glyph, separate from the battery so it never reads as charge time.
        H.Block(new Rect(x+162,29,18,18),H.Hint,9);
        H.Block(new Rect(x+164,31,14,14),Ink,7);
        H.Block(new Rect(x+170,33,2,6),H.Hint);
        H.Block(new Rect(x+170,37,5,2),H.Hint);
        H.Text(new Rect(x+185,15,98,44),FormatTime(seconds),18,Light,true,true);
    }

    private void DrawMessage()
    {
        if (string.IsNullOrEmpty(feedback)) return;
        // The virtual screen is at least 1000 px wide, including at low resolutions.
        if (lastMessage != feedback)
        {
            lastMessage = feedback;
            displayMessage = H.WrapHint(feedback,535);
            messageWidth = Mathf.Clamp(H.Measure(displayMessage,16)+3,120,535);
            messageHeight = Mathf.Max(38,H.Lines(displayMessage,16,messageWidth)+16);
        }
        float width = messageWidth, height = messageHeight;
        bool recent = resultTime>0;
        Color signal = recent ? (rejected ? Coral : Mint) : H.Hint;
        H.Plate(new Rect(16,68,width+53,height));
        H.Block(new Rect(29,68+height/2-10,20,20),signal,10);
        H.Text(new Rect(29,67+height/2-10,20,20),recent ? (rejected ? "!" : "✓") : "i",14,Ink,true,true);
        H.Text(new Rect(58,68,width,height),displayMessage,16,Light,false,false,true);
    }

    private void DrawFocus(string action)
    {
        float x=H.Width*.5f, y=H.Height*.5f;
        bool focus=!string.IsNullOrWhiteSpace(action);
        Color tint=resultTime>1.55f ? (rejected ? Coral : Mint) : Gold;
        H.Block(new Rect(x-3,y-3,6,6),Ink,3);
        H.Block(new Rect(x-2,y-2,4,4),focus ? tint : Light,2);
        if (!focus) return;

        for (int dx=-1;dx<=1;dx+=2)
        for (int dy=-1;dy<=1;dy+=2)
        {
            float left=x+(dx<0 ? -12 : 5), top=y+(dy<0 ? -12 : 5);
            float a=x+(dx<0 ? -12 : 10), b=y+(dy<0 ? -12 : 10);
            H.Block(new Rect(a-1,top-1,4,9),Ink);
            H.Block(new Rect(left-1,b-1,9,4),Ink);
            H.Block(new Rect(a,top,2,7),tint);
            H.Block(new Rect(left,b,7,2),tint);
        }

        float width=Mathf.Min(H.Measure(action,17,true)+4,Mathf.Min(470,H.Width-710));
        float height=Mathf.Max(46,H.Lines(action,17,width,true)+18);
        float py=checkpoint==Checkpoint.Transmission ? H.Height-height-76 : y+34;
        float px=Mathf.Round(x-(width+68)*.5f);
        H.Plate(new Rect(px,py,width+68,height));
        H.Block(new Rect(px+8,py+height/2-15,31,30),tint,4);
        H.Text(new Rect(px+8,py+height/2-16,31,30),"E",18,Ink,true,true);
        H.Text(new Rect(px+50,py,width,height),action,17,Light,true,false,true);
    }

    private void DrawInstruments()
    {
        // The four older schematics draw from y=44. Leave their local grid
        // unchanged while moving its origin below the cell/clock strip.
        if (checkpoint is Checkpoint.Transmission or Checkpoint.Rotor or Checkpoint.Induction or Checkpoint.Generator)
        {
            GUI.BeginGroup(new Rect(0,24,H.Width,H.Height-24));
            if (checkpoint==Checkpoint.Transmission) transmission.DrawHud(player.TargetDevice());
            if (checkpoint==Checkpoint.Rotor) rotor.DrawHud(player.TargetDevice());
            if (checkpoint==Checkpoint.Induction) induction.DrawHud();
            if (checkpoint==Checkpoint.Generator) generator.DrawHud();
            GUI.EndGroup();
            return;
        }
        switch (checkpoint)
        {
            case Checkpoint.DualFeed: H.Status(dualFeed.Status); break;
            case Checkpoint.Optical: DrawPair(optics.Status); break;
            case Checkpoint.Cable: DrawPair(cable.Status); break;
            case Checkpoint.Transformer: transformer.DrawHud(); break;
            case Checkpoint.Emergency: emergency.DrawHud(); break;
            case Checkpoint.Cascade: cascade.DrawHud(player); break;
            case Checkpoint.Manifold: manifold.DrawHud(player); break;
            case Checkpoint.Thaw: thaw.DrawHud(player); break;
            case Checkpoint.Frost: frost.DrawHud(); break;
            case Checkpoint.Steam: H.Readout(steam.Status); break;
            case Checkpoint.Blower: H.Readout(blower.Status); break;
            case Checkpoint.Purification:
                H.Readout(purification.Status);
                H.Readout(purification.Goal,1);
                break;
            case Checkpoint.BranchHall: H.Readout(branch.Status); break;
            case Checkpoint.TurbineHall:
                H.Readout(turbine.Allocation);
                H.Readout(turbine.Status,1);
                break;
            case Checkpoint.PressureHall:
                H.Readout(pressure.Allocation);
                H.Readout(pressure.Status,1);
                break;
            case Checkpoint.HeatExchange: H.Readout(exchange.Status); break;
            case Checkpoint.Intake:
            case Checkpoint.Reservoir: H.Readout(Cooling.Status); break;
        }
    }

    private static void DrawPair(string status)
    {
        int split = status.IndexOf('\n');
        if (split<0) H.Readout(status);
        else
        {
            H.Readout(status.Substring(0,split));
            H.Readout(status.Substring(split+1),1);
        }
    }
}
