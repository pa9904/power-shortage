using UnityEngine;

public static class FrostMap
{
    private static readonly Color Ink = new Color32(11, 25, 37, 255);
    private static readonly Color Water = new Color32(37, 67, 85, 255);
    private static readonly Color Ice = new Color32(159, 195, 213, 255);
    private static readonly Color Frozen = new Color32(65, 212, 255, 255);
    private static readonly Color Goal = new Color32(110, 248, 184, 255);
    private static readonly Color Raft = new Color32(255, 197, 69, 255);
    private static GUIStyle label;

    internal static void Draw(int position, int destination, float progress, int phase, bool driving)
    {
        if (Event.current.type != EventType.Repaint) return;
        bool moving = position != destination;
        int step = Mathf.Clamp(Screen.height / 23, 22, 30);
        int board = 7 * step;
        int width = board + 72;
        int x = Screen.width - 16 - width;
        int y = 46;
        int left = x + 36, top = y + 56;
        var previous = GUI.color;
        label ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter, padding = new RectOffset(),
            fontSize = 14, wordWrap = false, normal = { textColor = Color.white }
        };
        label.font = GUI.skin.font;

        void Fill(int px, int py, int w, int h, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(new Rect(px, py, w, h), Texture2D.whiteTexture);
        }
        void Text(int cx, int cy, string text, Color tint)
        {
            GUI.color = tint;
            GUI.Label(new Rect(cx - 90, cy - 11, 180, 22), text, label);
        }

        Fill(x, y, width, board + 144, new Color32(11, 25, 37, 242));
        int mid = x + width / 2;
        int target = phase == 0 ? 21 : phase == 1 ? 27 : 45;
        Text(mid, y + 16, phase == 0 ? "목표   1번 부두" : phase == 1 ? "목표   2번 부두" : "목표   출구", Goal);
        Text(mid, top - 13, "W", Color.white);
        Text(mid, top + board + 13, "S", Color.white);
        Text(left - 16, top + board / 2, "A", Color.white);
        Text(left + board + 16, top + board / 2, "D", Color.white);

        for (int i = 0; i < 49; i++)
        {
            int px = left + (i % 7) * step;
            int py = top + (6 - i / 7) * step;
            bool blocked = FrostHall.Blocked(i, phase);
            Color tile = blocked ? (i == 20 || i == 39 ? Frozen : Ice) : Water;
            if (i == target) tile = Goal;
            Fill(px + 1, py + 1, step - 2, step - 2, tile);
            string mark = i switch { 3 => "입", 21 => "1", 27 => "2", 45 => "출", _ => null };
            if (!moving && i == position)
            {
                Fill(px + 4, py + 4, step - 8, step - 8, Raft);
                mark ??= "●";
            }
            if (mark != null)
                Text(px + step / 2, py + step / 2, mark, i == position || i == target ? Ink : Color.white);
        }
        if (moving)
        {
            float col = Mathf.Lerp(position % 7, destination % 7, progress);
            float row = Mathf.Lerp(position / 7, destination / 7, progress);
            Fill(left + Mathf.RoundToInt(col*step) + 4, top + Mathf.RoundToInt((6-row)*step) + 4,
                 step-8, step-8, Raft);
        }
        int footer = top + board + 42;
        Text(mid - 70, footer, "운반대", Raft);
        Text(mid, footer, "빙벽", Ice);
        Text(mid + 70, footer, "결빙", Frozen);
        Text(mid, footer + 26, moving ? "이동 중" : driving ? "지도 기준 WASD" : "입  입구     출  출구", Color.white);
        GUI.color = previous;
    }
}
