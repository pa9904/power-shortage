using UnityEngine;

// Coordinates are shared with the puzzle maps. Only the gameplay overlay is scaled.
internal static class FacilityHud
{
    internal static int Width { get; private set; }
    internal static int Height { get; private set; }
    internal static float Scale { get; private set; }
    internal static readonly Color Glass = new Color32(10, 23, 34, 234);
    internal static readonly Color TextColor = new Color32(243, 248, 250, 255);
    internal static readonly Color Accent = new Color32(110, 235, 198, 255);
    internal static readonly Color Hint = new Color32(187, 210, 223, 255);
    internal static readonly Color Edge = new Color32(111, 154, 175, 130);
    private static GUIStyle type;
    private static readonly GUIContent content = new();

    internal static void Begin()
    {
        Scale = Mathf.Min(Mathf.Max(1, Screen.height/810f), Screen.width/1000f, Screen.height/590f);
        Width = Mathf.RoundToInt(Screen.width/Scale);
        Height = Mathf.RoundToInt(Screen.height/Scale);
        GUI.matrix = Matrix4x4.Scale(new Vector3(Scale,Scale,1));
        type ??= new GUIStyle { padding = new RectOffset(), richText = false };
        type.font = WorkshopSign.KoreanFont;
    }

    internal static void Block(Rect r, Color tint, float radius = 0)
    {
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,tint,0,radius);
    }

    internal static void Plate(Rect r)
    {
        Block(new Rect(r.x,r.y+2,r.width,r.height),new Color(0,0,0,.28f),5);
        Block(r,Glass,5);
        Block(new Rect(r.x+5,r.y,r.width-10,1),Edge);
    }

    private static GUIContent Prepare(string value, int size, bool bold, bool wrap)
    {
        type.fontSize = size;
        type.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        type.wordWrap = wrap;
        content.text = value;
        return content;
    }

    internal static float Measure(string value, int size, bool bold = false)
        => Mathf.Ceil(type.CalcSize(Prepare(value,size,bold,false)).x);

    internal static float Lines(string value, int size, float width, bool bold = false)
        => Mathf.Ceil(type.CalcHeight(Prepare(value,size,bold,true),width));

    // Prefer a sentence break. Otherwise keep a short Korean ending with its word.
    internal static string WrapHint(string value, float width)
    {
        if (Measure(value,16)+3 <= width || value.Contains('\n')) return value;
        int gap = value.IndexOf(". ",System.StringComparison.Ordinal) + 1;
        if (gap == 0 || gap < value.Length/4 || gap > value.Length*3/4)
        {
            int mid = value.Length/2;
            int left = value.LastIndexOf(' ',mid);
            int right = value.IndexOf(' ',mid);
            gap = right < 0 || (left >= 0 && mid-left < right-mid) ? left : right;
        }
        return gap > 0 ? value.Remove(gap,1).Insert(gap,"\n") : value;
    }

    internal static void Text(Rect r, string value, int size, Color tint,
        bool bold = false, bool center = false, bool wrap = false)
    {
        type.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        type.normal.textColor = tint;
        GUI.Label(r,Prepare(value,size,bold,wrap),type);
    }

    internal static void Readout(string value, int row = 0)
    {
        var r = new Rect(Width-306,68+38*row,290,36);
        Plate(r);
        Block(new Rect(r.x+1,r.y+7,3,r.height-14),row==0 ? Accent : Edge);
        int size = Measure(value,15)>266 ? 13 : 15;
        Text(r,value,size,TextColor,false,true);
    }

    // Below the left-hand message, above the controls, outside the route map.
    internal static void Status(string value)
    {
        float w = Mathf.Min(Width-340,Mathf.Max(194,Measure(value,15)+32));
        var r = new Rect(16,Height-102,w,36);
        Plate(r);
        Block(new Rect(16,r.y+7,3,22),Accent);
        Text(r,value,15,TextColor,false,true);
    }

    internal static void Key(Rect r,string key)
    {
        Block(r,new Color32(56,79,95,255),4);
        Block(new Rect(r.x,r.y,r.width,r.height-2),new Color32(39,59,73,255),4);
        Text(new Rect(r.x,r.y-1,r.width,r.height),key,14,TextColor,true,true);
    }

    internal static void Controls(bool rail,bool sailing,bool compact)
    {
        if (compact)
        {
            Plate(new Rect(16,Height-54,126,38));
            Key(new Rect(24,Height-47,44,24),"Tab");
            Text(new Rect(78,Height-54,60,38),"조작법",14,Hint);
            return;
        }

        // Two passes keep the key strip snug around the actual Korean text.
        float x=0;
        for (int pass=0;pass<2;pass++)
        {
            if (pass==1) Plate(new Rect(16,Height-59,x-22,43));
            x=26;
            void Bind(string key,string action)
            {
                float keyWidth=Mathf.Max(26,Measure(key,14,true)+16);
                float labelWidth=Measure(action,14);
                if (pass==1)
                {
                    Key(new Rect(x,Height-50,keyWidth,26),key);
                    Text(new Rect(x+keyWidth+8,Height-59,labelWidth+3,43),action,14,TextColor);
                }
                x+=keyWidth+labelWidth+24;
            }
            Bind("WASD",rail ? "발차" : sailing ? "지도 방향으로 출발" : "이동");
            if (rail)
            {
                Bind("Z","한 수 취소");
                Bind("T","선로 초기화");
            }
            Bind("E",rail ? "관제 종료" : sailing ? "정차 후 셀 회수" : "상호작용");
            Bind("R",rail ? "구역 초기화" : "퍼즐 초기화");
            Bind("Esc","일시정지");
        }
    }
}
