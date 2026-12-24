using UnityEngine;

internal static class ManifoldMap
{
    private static readonly Color Ink = new Color32(11, 25, 37, 255);
    private static readonly Color Track = new Color32(38, 64, 83, 255);
    private static readonly Color Muted = new Color32(164, 186, 200, 255);
    private static readonly Color Deck = new Color32(114, 216, 255, 255);
    private static readonly Color You = new Color32(255, 197, 69, 255);
    private static readonly Color Goal = new Color32(97, 245, 165, 255);
    private static readonly Color Preview = new Color32(227, 184, 255, 255);
    private static GUIStyle label;

    internal static void Draw(int[] lanes, int[] preview, int here, int phase, bool powered, string status)
    {
        GUI.Box(new Rect(16, Screen.height - 48, 400, 32), status);
        if (Event.current.type != EventType.Repaint) return;

        var previous = GUI.color;
        label ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter, padding = new RectOffset(),
            fontSize = 14, wordWrap = false, normal = { textColor = Color.white }
        };
        label.font = GUI.skin.font;
        int center = Screen.width - 161;
        const int top = 46;
        int X(int lane) => center + (lane - 2) * 54;
        int Y(int bridge) => top + 265 - bridge * 70;

        void Box(int x, int y, int w, int h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(x - w / 2, y - h / 2, w, h), Texture2D.whiteTexture);
        }
        void Text(int x, int y, string text, Color color)
        {
            GUI.color = color;
            GUI.Label(new Rect(x - 140, y - 11, 280, 22), text, label);
        }

        Box(center, top + 180, 290, 360, new Color32(11, 25, 37, 245));
        const int first = ManifoldHall.Supply, second = ManifoldHall.Return;
        string supply = $"공급   A와 B를 {first + 1}번에 맞추기";
        string drain = $"환수   B와 C를 {second + 1}번에 맞추기";
        const string line = "순환   A, B, C를 모두 3번에 맞추기";
        const string exit = "셀을 들고 출구로 이동";
        bool ready = phase == 3 && !powered;
        string objective = ManifoldHall.CanOpen(lanes, phase) && powered ? "정렬 완료 · 셀 회수" :
            ManifoldHall.CanOpen(lanes, phase)
            ? (phase == 0 ? "정렬 완료 · 공급 밸브 열기" : "정렬 완료 · 환수 밸브 열기")
            : phase switch { 0 => supply, 1 => drain, 2 => line, _ => ready ? exit : "출구 잠김 · 셀 회수" };
        Text(center, top + 17, objective, Goal);
        Text(center, top + 39, phase switch
        {
            0 => "다음 · " + drain,
            1 => "다음 · " + line,
            2 => "다음 · " + exit,
            _ => "냉매 순환 완료"
        }, Muted);

        for (int lane = 0; lane < 5; lane++)
            Text(X(lane), top + 61, (lane + 1).ToString(), Muted);
        Text(center, top + 85, "출구", here > 2 ? You : ready ? Goal : Muted);
        Text(center, top + 305, "입구", here < 0 ? You : Muted);
        if (!powered && lanes[0] == 2) Box(center, Y(0) + 21, 5, 14, Deck);
        if (ready) Box(center, Y(2) - 21, 5, 14, Deck);

        // Only current positions make a link. Arrow previews never imply a walkable path.
        for (int i = 0; i < 2; i++)
        {
            int y = Y(i) - 35;
            if (!powered && lanes[i] == lanes[i + 1]) Box(X(lanes[i]), y, 5, 44, Deck);
            int x = X(i == 0 ? first : second);
            Box(x, y, 46, 22, phase > i ? Deck : phase == i ? Goal : Track);
            Text(x, y, i == 0 ? "공급" : "환수", phase >= i ? Ink : Muted);
        }

        for (int i = 0; i < 3; i++)
        {
            int y = Y(i);
            int target = phase switch
            {
                0 when i != 2 => first,
                1 when i != 0 => second,
                2 => 2,
                _ => -1
            };
            if (target >= 0) Box(X(target), y, 44, 36, Goal);
            for (int lane = 0; lane < 5; lane++)
                Box(X(lane), y, 40, 32, lane == lanes[i] ? (here == i ? You : Deck) : Track);
            Text(X(lanes[i]), y, ((char)('A' + i)).ToString(), Ink);
            if (preview != null && preview[i] != lanes[i])
                Text(X(preview[i]), y, preview[i] > lanes[i] ? "→" : "←", Preview);
        }
        Text(center - 90, top + 336, "내 위치", You);
        Text(center, top + 336, "목표", Goal);
        Text(center + 90, top + 336, "이동 예상", Preview);
        GUI.color = previous;
    }
}
