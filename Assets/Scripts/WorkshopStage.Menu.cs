using System;
using UnityEngine;

public sealed partial class WorkshopStage
{
    private enum ScreenMode { Title, ConfirmNew, Playing, Paused, StageClear, Rooms, PracticeClear }
    private ScreenMode screen = ScreenMode.Title;
    private float previousSpeed;
    private int roomTab;
    private static readonly string[] Wings = { "정비동", "물류 구역", "냉각동", "발전동" };

    private static string CompletionTitle(Checkpoint point) =>
        point == Checkpoint.Surface ? "시설 전력 복구 · 지상 탈출" : Wings[StageOf(point) - 1] + " 완료";

    // Save IDs also include retired rooms, intermediate saves and result screens.
    private static readonly Checkpoint[][] Rooms =
    {
        new[] { Checkpoint.Workshop, Checkpoint.Cargo, Checkpoint.Wiring, Checkpoint.FreightMaintenance,
            Checkpoint.CircuitTesting, Checkpoint.Isolation, Checkpoint.LoadTesting },
        new[] { Checkpoint.Logistics, Checkpoint.Sorting, Checkpoint.CrossTransfer, Checkpoint.Shipping,
            Checkpoint.Linked, Checkpoint.TransferYard, Checkpoint.Canal, Checkpoint.RailControl,
            Checkpoint.BalanceLift, Checkpoint.MagneticDock, Checkpoint.CargoPress, Checkpoint.DrainHall,
            Checkpoint.FerryHall, Checkpoint.LogisticsCore },
        new[] { Checkpoint.Intake, Checkpoint.Reservoir, Checkpoint.HeatExchange, Checkpoint.PressureHall,
            Checkpoint.TurbineHall, Checkpoint.BranchHall, Checkpoint.Purification, Checkpoint.Blower,
            Checkpoint.Steam, Checkpoint.Frost, Checkpoint.Thaw, Checkpoint.Manifold, Checkpoint.Cascade },
        new[] { Checkpoint.Emergency, Checkpoint.Transformer, Checkpoint.MainBreaker, Checkpoint.Cable, Checkpoint.Optical, Checkpoint.Transmission, Checkpoint.DualFeed, Checkpoint.Rotor, Checkpoint.Induction, Checkpoint.Generator }
    };

    private static Checkpoint PracticeLimit => SavedCheckpoint switch
    {
        Checkpoint.ReturnLoop => Checkpoint.LoadTesting,
        var point => point
    };

    private void SetScreen(ScreenMode next)
    {
        if (screen == next) return;
        if (screen == ScreenMode.Paused)
        {
            Time.timeScale = previousSpeed;
            if (next == ScreenMode.Playing) sounds?.Resume();
            else sounds?.StopDevices();
        }
        if (next == ScreenMode.Paused)
        {
            sounds?.Pause();
            previousSpeed = Time.timeScale;
            Time.timeScale = 0;
        }
        screen = next;
        WorkshopPlayer.SetCursor(IsPlaying);
    }

    private void OnDisable()
    {
        if (screen == ScreenMode.Paused) SetScreen(ScreenMode.Title);
        sounds?.StopDevices();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused && IsPlaying) SetScreen(ScreenMode.Paused);
    }

    internal void HandleEscape()
    {
        if (IsPlaying) SetScreen(ScreenMode.Paused);
        else if (screen == ScreenMode.Paused) SetScreen(ScreenMode.Playing);
        else if (screen is ScreenMode.ConfirmNew or ScreenMode.Rooms or ScreenMode.PracticeClear)
            LeaveRoom(ScreenMode.Title);
    }

    private void LeaveRoom(ScreenMode next)
    {
        // Reset also cancels transports and restores the first-person camera.
        if (screen == ScreenMode.Paused) ResetPuzzle();
        practiceStart = null;
        SetScreen(next);
    }

    private void OpenRooms()
    {
        if (!practiceStart.HasValue)
        {
            var limit = PracticeLimit;
            roomTab = StageOf(limit) - 1;
            if (roomTab > 0 && Rooms[roomTab][0] == limit) roomTab--;
        }
        LeaveRoom(ScreenMode.Rooms);
    }

    private void StartPractice(Checkpoint room)
    {
        int tab = StageOf(room) - 1;
        if (room >= PracticeLimit || Array.IndexOf(Rooms[tab], room) < 0) return;
        roomTab = tab;
        practiceStart = checkpoint = room;
        seconds = 0;
        ResetPuzzle();
        SetScreen(ScreenMode.Playing);
    }

    private void RestartPuzzle()
    {
        ResetPuzzle();
        SetScreen(ScreenMode.Playing);
    }

    private static readonly Color Ink = new Color32(12, 23, 33, 255);
    private static readonly Color Panel = new Color32(17, 32, 45, 255);
    private static readonly Color Slate = new Color32(37, 57, 73, 255);
    private static readonly Color Light = new Color32(238, 246, 250, 255);
    private static readonly Color Muted = new Color32(164, 186, 201, 255);
    private static readonly Color Mint = new Color32(110, 235, 198, 255);
    private static readonly Color Gold = new Color32(255, 210, 100, 255);
    private GUIStyle menuText;

    private static void Fill(Rect area, Color tint)
    {
        var old = GUI.color;
        GUI.color = tint;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void Label(Rect area, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
    {
        menuText ??= new GUIStyle { font = WorkshopSign.KoreanFont };
        menuText.fontSize = size;
        menuText.alignment = align;
        menuText.normal.textColor = color;
        GUI.Label(area, text, menuText);
    }

    private bool Button(Rect area, string text, bool primary = false, bool enabled = true, int number = 0)
    {
        bool hover = enabled && area.Contains(Event.current.mousePosition);
        var tint = !enabled ? Ink : primary ? Gold : Slate;
        Fill(area, hover ? Color.Lerp(tint, Light, .16f) : tint);
        if (hover) Fill(new Rect(area.x, area.y, 4, area.height), primary ? Light : Mint);
        if (number > 0)
        {
            Label(new Rect(area.x + 20, area.y, 36, area.height), number.ToString("00"), 15, enabled ? Mint : Muted);
            Label(new Rect(area.x + 63, area.y, area.width - 70, area.height), text, 17, enabled ? Light : Muted);
        }
        else Label(area, text, 17, primary ? Ink : enabled ? Light : Muted, TextAnchor.MiddleCenter);
        if (!enabled || !GUI.Button(area, GUIContent.none, GUIStyle.none)) return false;
        sounds?.Click();
        return true;
    }

    private void DrawBackdrop()
    {
        var display = new Rect(0, 0, Screen.width, Screen.height);
        if (screen == ScreenMode.Paused)
        {
            Fill(display, new Color(.01f, .04f, .08f, .72f));
            return;
        }

        // Keep exit signs and the held cell out of the title and results.
        Fill(display, new Color32(7, 17, 26, 255));
        var trace = new Color32(27, 53, 68, 255);
        var center = display.center;
        for (int i = 0; i < 3; i++)
        {
            float x = Mathf.Round(display.width * (.09f + .057f * i));
            float y = Mathf.Round(display.height * (.19f + .075f * i));
            float lead = Mathf.Round(center.y - 52 + 26 * i);
            Fill(new Rect(0, y, x, 2), trace);
            Fill(new Rect(x, y, 2, lead - y), trace);
            Fill(new Rect(x, lead, center.x - x, 2), trace);
            Fill(new Rect(x - 3, y - 3, 8, 8), i == 0 ? Gold : Slate);
            Fill(new Rect(display.width - x, display.height - y, x, 2), trace);
            Fill(new Rect(display.width - x, display.height - lead, 2, lead - y), trace);
            Fill(new Rect(center.x, display.height - lead, center.x - x, 2), trace);
            Fill(new Rect(display.width - x - 3, display.height - y - 3, 8, 8), i == 0 ? Mint : Slate);
        }
    }

    private void DrawMenu()
    {
        bool rooms = screen == ScreenMode.Rooms;
        float width = rooms ? 680 : 500;
        float height = rooms ? 556 : 382;
        float scale = Mathf.Min(1, Mathf.Min((Screen.width - 16) / width, (Screen.height - 16) / height));
        DrawBackdrop();
        var matrix = GUI.matrix;
        GUIUtility.ScaleAroundPivot(Vector2.one * scale, Vector2.zero);
        var box = new Rect((Screen.width / scale - width) / 2, (Screen.height / scale - height) / 2, width, height);
        GUI.BeginGroup(box);
        Fill(new Rect(0, 0, width, height), Panel);
        Fill(new Rect(0, 0, width, 3), Slate);
        Fill(new Rect(0, 0, 94, 3), Gold);
        if (rooms) DrawRooms();
        else DrawActions();
        GUI.EndGroup();
        GUI.matrix = matrix;
    }

    private void Header(string caption, string heading, string detail)
    {
        // The yellow cell and blue socket mirror the first puzzle.
        Fill(new Rect(420, 40, 48, 48), Slate);
        Fill(new Rect(426, 46, 36, 36), new Color32(78, 159, 202, 255));
        Fill(new Rect(432, 52, 24, 24), Gold);
        if (sounds != null && (screen == ScreenMode.Title || screen == ScreenMode.Paused)
            && Button(new Rect(292, 18, 112, 32), sounds.Enabled ? "효과음 켬" : "효과음 끔"))
            sounds.Toggle();
        Label(new Rect(32, 24, 252, 24), caption, 15, Mint);
        Label(new Rect(30, 51, 440, 48), heading, 32, Light);
        Label(new Rect(32, 103, 440, 28), detail, 16, Muted);
    }

    private bool ActionButton(int row, string text, bool primary = false, bool enabled = true) =>
        Button(new Rect(32, 149 + row * 58, 436, 48), text, primary, enabled);

    private void Footer(string text) =>
        Label(new Rect(32, 326, 436, 34), text, 15, Muted);

    private void DrawActions()
    {
        string location = $"{StageNumber}스테이지  /  {ZoneName}";
        switch (screen)
        {
            case ScreenMode.Title:
                bool saved = PlayerPrefs.HasKey(SaveKey);
                var point = SavedCheckpoint;
                string last = IsStageEnd(point) ? CompletionTitle(point) : NameOf(point);
                Header("지하 시설  /  전력 복구", "전력 부족",
                    saved ? $"최근 기록    {StageOf(point)}스테이지  ·  {last}" : "전력 셀 하나로 정전된 시설을 빠져나가세요.");
                if (ActionButton(0, saved ? "이어하기" : "새 게임", true)) Begin(saved);
                if (ActionButton(1, "구역 연습", false, PracticeLimit > Checkpoint.Workshop)) OpenRooms();
                if (saved && Button(new Rect(32, 265, 213, 48), "새 게임")) SetScreen(ScreenMode.ConfirmNew);
                if (Button(new Rect(saved ? 255 : 32, 265, saved ? 213 : 436, 48), "게임 종료")) Application.Quit();
                Footer(saved ? "완료한 구역을 본편 기록과 별개로 연습할 수 있습니다." :
                    "첫 구역을 마치면 구역 연습이 열립니다.");
                break;
            case ScreenMode.ConfirmNew:
                Header("새 게임", "처음부터 시작할까요?", "본편 기록과 연습할 수 있는 구역이 초기화됩니다.");
                if (ActionButton(0, "돌아가기", true)) SetScreen(ScreenMode.Title);
                if (ActionButton(1, "기록을 지우고 새 게임 시작")) Begin(false);
                break;
            case ScreenMode.Paused:
                Header(practiceStart.HasValue ? "구역 연습  /  일시정지" : "본편  /  일시정지", ZoneName,
                    $"{StageNumber}스테이지     {FormatTime(seconds)}");
                if (ActionButton(0, "계속하기     Esc", true)) SetScreen(ScreenMode.Playing);
                if (ActionButton(1, "현재 퍼즐 초기화")) RestartPuzzle();
                if (practiceStart.HasValue)
                {
                    if (ActionButton(2, "연습 구역 선택")) OpenRooms();
                    Footer("연습 시간과 퍼즐 상태는 저장되지 않습니다.");
                }
                else
                {
                    if (ActionButton(2, "제목 화면으로")) LeaveRoom(ScreenMode.Title);
                    Footer("제목으로 나가면 마지막 체크포인트부터 다시 시작합니다.");
                }
                break;
            case ScreenMode.PracticeClear:
                Header("구역 연습  /  완료", ZoneName, $"연습 시간     {FormatTime(seconds)}");
                if (ActionButton(0, "다시 도전", true)) StartPractice(practiceStart.Value);
                if (ActionButton(1, "연습 구역 선택")) OpenRooms();
                if (ActionButton(2, "제목 화면으로")) LeaveRoom(ScreenMode.Title);
                Footer("본편의 체크포인트와 시간은 그대로입니다.");
                break;
            case ScreenMode.StageClear:
                double total = Math.Floor(maintenanceSeconds) + Math.Floor(logisticsSeconds) + Math.Floor(seconds);
                if (StageNumber == 4) total += Math.Floor(coolingSeconds);
                string record = $"완료 시간   {FormatTime(seconds)}";
                if (StageNumber >= 3) record += $"      총 플레이 시간   {FormatTime(total)}";
                Header(location, CompletionTitle(checkpoint), record);
                if (StageNumber == 1 && ActionButton(0, "2스테이지 물류 구역 시작", true)) BeginLogistics();
                else if (StageNumber == 2 && ActionButton(0, "3스테이지 냉각동 시작", true)) BeginCooling();
                else if (StageNumber == 3 && ActionButton(0, "4스테이지 발전동 시작", true)) BeginGeneration();
                else if (StageNumber == 4)
                    Label(new Rect(32, 149, 436, 48), "발전동 송전 정상   ·   지상 도착", 18, Gold);
                if (ActionButton(1, "구역 연습")) OpenRooms();
                if (ActionButton(2, "제목 화면으로")) LeaveRoom(ScreenMode.Title);
                if (StageNumber == 4)
                    Footer($"정비 {FormatTime(maintenanceSeconds)}   물류 {FormatTime(logisticsSeconds)}   냉각 {FormatTime(coolingSeconds)}");
                else if (StageNumber >= 2)
                    Footer($"정비동    {FormatTime(maintenanceSeconds)}" +
                        (StageNumber == 3 ? $"        물류 구역    {FormatTime(logisticsSeconds)}" : ""));
                break;
        }
    }

    private void DrawRooms()
    {
        var limit = PracticeLimit;
        Label(new Rect(30, 20, 218, 46), "구역 연습", 29, Light);
        Label(new Rect(204, 24, 444, 40), "본편 기록은 그대로 유지됩니다.", 16, Mint, TextAnchor.MiddleRight);
        for (int tab = 0; tab < Rooms.Length; tab++)
        {
            int count = 0;
            foreach (var room in Rooms[tab])
                if (room < limit) count++;
            string title = $"{Wings[tab]}    {count} / {Rooms[tab].Length}";
            if (Button(new Rect(32 + tab * 156, 82, 148, 44), title, tab == roomTab)) roomTab = tab;
        }

        var list = Rooms[roomTab];
        for (int i = 0; i < list.Length; i++)
        {
            bool open = list[i] < limit;
            string name = open ? NameOf(list[i]) : "미완료";
            var tile = new Rect(32 + (i % 2) * 312, 146 + (i / 2) * 47, 304, 40);
            if (Button(tile, name, false, open, i + 1)) StartPractice(list[i]);
        }
        if (Button(new Rect(32, 486, 172, 44), "제목으로    Esc")) SetScreen(ScreenMode.Title);
        Label(new Rect(214, 486, 434, 44), "완료한 구역을 선택하면 바로 시작합니다.", 15, Muted, TextAnchor.MiddleRight);
    }
}
