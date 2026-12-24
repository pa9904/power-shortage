using UnityEngine;

internal static class CascadeMap
{
    private static readonly Color Ink = new Color32(11, 25, 37, 255);
    private static readonly Color Tile = new Color32(38, 64, 83, 255);
    private static readonly Color Muted = new Color32(176, 197, 211, 255);
    private static readonly Color Flow = new Color32(114, 216, 255, 255);
    private static readonly Color You = new Color32(255, 197, 69, 255);
    private static readonly Color Goal = new Color32(97, 245, 165, 255);
    private static readonly Color Added = new Color32(227, 184, 255, 255);
    private static readonly Color Lost = new Color32(255, 138, 126, 255);
    private static GUIStyle label;

    private static string Arrow(int from, int to) => (to - from) switch
    {
        4 => "↑", -4 => "↓", 1 => "→", -1 => "←", _ => ""
    };

    // A bridge still connects the same two stations if the flow reverses.
    private static bool Connected(int[] path, int a, int b)
    {
        for (int i = 1; i < path.Length; i++)
            if ((path[i-1] == a && path[i] == b) || (path[i-1] == b && path[i] == a))
                return true;
        return false;
    }

    internal static void Draw(int[] route, int[] preview, int mask, int phase, int here, int cellNode, string status)
    {
        var tint = GUI.color;
        GUI.color = Ink;
        GUI.DrawTexture(new Rect(16, Screen.height - 48, 380, 32), Texture2D.whiteTexture);
        GUI.color = tint;
        GUI.Box(new Rect(16, Screen.height - 48, 380, 32), status);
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
        int X(int node) => center - 102 + node % 4 * 68;
        int Y(int node) => top + 84 + (3 - node / 4) * 66;
        void Box(int x, int y, int w, int h, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(new Rect(x - w/2, y - h/2, w, h), Texture2D.whiteTexture);
        }
        void Text(int x, int y, string text, Color tint)
        {
            GUI.color = tint;
            GUI.Label(new Rect(x - 140, y - 11, 280, 22), text, label);
        }

        Box(center, top + 193, 290, 386, new Color32(11, 25, 37, 245));
        string objective = phase switch
        {
            0 => "1번에서 4번까지 냉매 공급",
            1 => "4번에서 1번과 13번을 거쳐 16번까지",
            _ => cellNode < 0 ? "셀을 들고 출구로 이동" : "16번에서 셀 회수"
        };
        Text(center, top + 17, objective, Goal);
        var cellColor = new Color32(255, 214, 93, 255);
        Text(center, top + 40, cellNode < 0 ? "전력 셀 보유 중" : $"전력 셀  ·  {cellNode + 1}번", cellColor);

        void Link(int a, int b)
        {
            bool active = Connected(route, a, b);
            bool next = preview == null ? active : Connected(preview, a, b);
            if (!active && !next) return;
            bool horizontal = Y(a) == Y(b);
            Box((X(a) + X(b))/2, (Y(a) + Y(b))/2, horizontal ? 68 : 6, horizontal ? 6 : 66,
                !active ? Added : !next ? Lost : Flow);
        }
        for (int i = 0; i < 16; i++)
        {
            if (i % 4 < 3) Link(i, i + 1);
            if (i < 12) Link(i, i + 4);
        }

        for (int i = 0; i < 16; i++)
        {
            int x = X(i), y = Y(i);
            bool goal = phase == 0 ? i == 3 : i == 15 || (phase == 1 && (i == 0 || i == 12));
            int next = phase == 0 && i == 3 ? -1 : CascadeHall.Next(i, mask);
            bool valve = next >= 0 && CascadeHall.Switchable(i);
            bool active = System.Array.IndexOf(route, i) >= 0;
            if (goal) Box(x, y, 56, 50, Goal);
            Box(x, y, 50, 44, i == here ? You : active ? Flow : Tile);
            if (cellNode == i)
            {
                Box(x+21,y-17,13,13,Ink);
                Box(x+21,y-17,9,9,cellColor);
            }
            bool light = active || i == here;
            Text(x, y - 9, next < 0 ? $"{i+1}" : $"{i+1} {Arrow(i, next)}", light ? Ink : Color.white);
            Text(x, y + 9, next < 0 ? "수신" : valve ? "밸브" : "고정", light ? Ink : valve ? Color.white : Muted);
        }
        Text(center - 91, top + 331, "내 위치", You);
        Text(center, top + 331, "경유·목표", Goal);
        Text(center + 91, top + 331, "냉매", Flow);
        if (preview == null)
            Text(center, top + 360, "밸브 조준 시 경로 변화 표시", Muted);
        else
        {
            Text(center - 65, top + 360, "전환 시 열림", Added);
            Text(center + 65, top + 360, "전환 시 닫힘", Lost);
        }
        GUI.color = previous;
    }
}
