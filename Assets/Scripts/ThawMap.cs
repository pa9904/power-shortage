using UnityEngine;

internal static class ThawMap
{
    private static readonly Color Ink = new Color32(11, 25, 37, 255);
    private static readonly Color Platform = new Color32(42, 70, 88, 255);
    private static readonly Color You = new Color32(255, 197, 69, 255);
    private static readonly Color Passable = new Color32(114, 216, 255, 255);
    private static readonly Color Closed = new Color32(153, 174, 189, 255);
    private static readonly Color Opening = new Color32(97, 245, 165, 255);
    private static readonly Color Closing = new Color32(255, 138, 126, 255);
    private static GUIStyle label;

    internal static void Draw(int position, int hot, int preview, float yaw)
    {
        if (Event.current.type != EventType.Repaint) return;
        int x = Screen.width - 306;
        const int y = 46;
        bool aiming = preview >= 0 && preview != hot;
        var previous = GUI.color;
        label ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter, padding = new RectOffset(),
            fontSize = 14, wordWrap = false, normal = { textColor = Color.white }
        };
        label.font = GUI.skin.font;

        void Box(int cx, int cy, int w, int h, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(new Rect(cx - w/2, cy - h/2, w, h), Texture2D.whiteTexture);
        }
        void Text(int cx, int cy, string text, Color tint)
        {
            GUI.color = tint;
            GUI.Label(new Rect(cx - 130, cy - 11, 260, 22), text, label);
        }

        int X(int node) => x + 41 + node % 3 * 104;
        int Y(int node) => y + 62 + (2 - node / 3) * 88;
        Box(x + 145, y + 165, 290, 330, new Color32(11, 25, 37, 245));
        string header = "가열 회로   " + (char)('A' + hot);
        if (aiming) header += "   →   " + (char)('A' + preview) + "   (전환 예상)";
        Text(x + 145, y + 19, header, Color.white);

        // Solid lines show current access. Only the labels preview the next valve setting.
        for (int edge = 0; edge < 12; edge++)
        {
            int a = ThawHall.From(edge), b = ThawHall.To(edge);
            int cx = (X(a) + X(b)) / 2, cy = (Y(a) + Y(b)) / 2;
            bool open = ThawHall.Open(edge, hot);
            bool change = aiming && open != ThawHall.Open(edge, preview);
            if (open) Box(cx, cy, X(a) == X(b) ? 6 : 104, Y(a) == Y(b) ? 6 : 88, Passable);
            char circuit = (char)('A' + ThawHall.Circuit(edge));
            string name = circuit + (ThawHall.IsDoor(edge) ? "문" : "다리");
            if (open || change)
                Box(cx, cy, 42, 22, change ? (open ? Closing : Opening) : Passable);
            Text(cx, cy, name, open || change ? Ink : Closed);
        }

        for (int node = 0; node < 9; node++)
        {
            bool here = node == position;
            int cx = X(node), cy = Y(node);
            Box(cx, cy, 54, 44, here ? You : Platform);
            string title = node == 0 ? "1 입구" : node == 8 ? "9 출구" : (node + 1).ToString();
            string pair = ThawHall.Pair(node);
            Text(cx, string.IsNullOrEmpty(pair) ? cy : cy - 9, title, here ? Ink : Color.white);
            if (!string.IsNullOrEmpty(pair)) Text(cx, cy + 9, pair, here ? Ink : Color.white);
        }
        // The map stays north-up while the player's view rotates.
        char facing = "↑↗→↘↓↙←↖"[Mathf.RoundToInt(yaw / 45f) % 8];
        Text(x + 55, y + 280, $"내 위치  {facing}", You);
        Text(x + 145, y + 280, "열린 길", Passable);
        Text(x + 235, y + 280, "막힌 길", Closed);
        if (aiming)
        {
            Text(x + 80, y + 307, "전환 시 열림", Opening);
            Text(x + 210, y + 307, "전환 시 닫힘", Closing);
        }
        else Text(x + 145, y + 307, "소켓 조준 시 통로 변화 표시", Color.white);
        GUI.color = previous;
    }
}
