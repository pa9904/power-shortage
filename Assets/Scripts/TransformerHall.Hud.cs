using UnityEngine;

public sealed partial class TransformerHall
{
    private GUIStyle hudLabel;

    internal void DrawHud()
    {
        if (Event.current.type != EventType.Repaint) return;

        Color ink = new Color32(11, 25, 37, 255);
        Color track = new Color32(38, 64, 83, 255);
        Color muted = new Color32(176, 197, 211, 255);
        Color blue = new Color32(114, 216, 255, 255);
        Color gold = new Color32(255, 197, 69, 255);
        Color green = new Color32(97, 245, 165, 255);
        var previous = GUI.color;
        hudLabel ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter, padding = new RectOffset(),
            fontSize = 14, wordWrap = false, normal = { textColor = Color.white }
        };
        hudLabel.font = GUI.skin.font;
        int centre = FacilityHud.Width - 161;
        const int top = 68;

        void Box(int x, int y, int w, int h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(centre + x - w / 2, top + y - h / 2, w, h), Texture2D.whiteTexture);
        }
        void Text(int x, int y, string value, Color color)
        {
            GUI.color = color;
            GUI.Label(new Rect(centre + x - 140, top + y - 11, 280, 22), value, hudLabel);
        }

        if (Ready || dock == Dock.Receiver)
        {
            FacilityHud.Plate(new Rect(centre-145,top,290,36));
            Text(0, 18, Ready ? "셀 회수 완료 · 출구로 이동" : "반출대에서 셀 회수", green);
        }
        else if (AtCrane && !Aligned)
        {
            FacilityHud.Plate(new Rect(centre-145,top,290,248));
            Text(0, 19, "상층 통로 · 가운데 줄에 철판 맞추기", green);
            Text(-84, 46, "반출대 쪽", muted);
            Text(84, 46, "승강기 쪽", muted);

            // Seen from the crane, the receiver is on the left and pushing moves a plate away.
            for (int i = 0; i < 3; i++)
            {
                int x = (1 - i) * 84;
                for (int row = -1; row <= 1; row++)
                {
                    int y = 119 - row * 42;
                    if (row == 0) Box(x, y, 82, 40, green);
                    Box(x, y, 78, 36, track);
                }
                bool held = Selected(i);
                int plate = 119 - lanes[i] * 42;
                Box(x, plate, 72, 30, held ? gold : blue);
                if (!held) continue;
                Text(x, plate, "집게", ink);
                if (!Moving && CanSlide(1)) Text(x, plate - 42, "↑", gold);
                if (!Moving && CanSlide(-1)) Text(x, plate + 42, "↓", gold);
            }
            Text(0, 202, Moving ? "크레인 작동 중" : !CanSlide(1) && !CanSlide(-1) ? "양쪽 끝에 걸림 · 집게 이동" : "집게 이동으로 잡을 철판 변경", gold);
            Text(-66, 228, "↑ 밀기", !Moving && CanSlide(1) ? Color.white : muted);
            Text(66, 228, "↓ 당기기", !Moving && CanSlide(-1) ? Color.white : muted);
        }
        else if (!raised)
        {
            FacilityHud.Plate(new Rect(centre-145,top,290,36));
            Text(0, 18, loaded ? "전력 셀 연결 · 승강기 탑승" : "입구 승강기 · 전력 셀 필요", gold);
        }
        else
        {
            FacilityHud.Plate(new Rect(centre-145,top,290,122));
            Text(0, 18, Moving ? "장치 작동 중" : "전력 셀 · " + (dock switch
            {
                Dock.Primary => "1차 변압기",
                Dock.Secondary => "2차 변압기",
                _ => "입구 승강기"
            }), gold);
            Box(-68, 59, 126, 48, track);
            Box(68, 59, 126, 48, track);
            Text(-68, 48, "1차 점검교", Color.white);
            Text(68, 48, "2차 점검교", Color.white);
            Text(-68, 69, dock == Dock.Secondary ? "연결" : "끊김", dock == Dock.Secondary ? blue : muted);
            Text(68, 69, pinned ? "고정" : dock == Dock.Primary ? "연결" : "끊김",
                pinned ? green : dock == Dock.Primary ? blue : muted);
            Text(0, 102, Aligned ? "상층 통로 연결 완료" : "상층 통로 · 철판 미정렬", Aligned ? green : muted);
        }
        GUI.color = previous;
    }
}
