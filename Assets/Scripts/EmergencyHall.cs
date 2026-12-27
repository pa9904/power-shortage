using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class EmergencyHall : MonoBehaviour
{
    internal const string Hint = "파란 배전반에 셀을 꽂으세요. 전력 3칸으로 기동기와 펌프를 함께 돌려야 합니다.";
    [SerializeField] private Transform socket;
    [SerializeField] private GameObject starterGate, pumpGate, exitGate;
    [SerializeField] private GameObject starterLight, bypassLight, pumpLight;
    private bool connected, starter, bypass, pump, latched, primed;
    internal bool Ready { get; private set; }
    private int PumpCost => primed ? 1 : 2;
    private int Load => (starter ? 2 : 0) + (bypass ? 1 : 0) + (pump ? PumpCost : 0);

    internal void Restore(bool complete)
    {
        connected = starter = bypass = pump = latched = primed = false;
        Ready = complete;
        Refresh();
    }

    private void Refresh()
    {
        starterGate.SetActive(!Ready && !starter && !latched);
        pumpGate.SetActive(!Ready && !pump);
        exitGate.SetActive(!Ready);
        starterLight.SetActive(Ready || starter);
        bypassLight.SetActive(bypass);
        pumpLight.SetActive(Ready || pump);
    }

    private string Goal => Ready ? (connected ? "자체 발전 중 · 셀을 회수하세요." : "중앙 통로로 나가세요.") :
        !connected ? Hint :
        primed ? "예압 완료 · 이제 펌프는 1칸만 필요합니다. 기동기와 펌프에 직접 전력을 공급하세요." :
        latched ? "릴레이 고정 · 보조 회로만으로도 기동 상태가 유지됩니다." :
        starter && bypass ? "왼쪽 기동실 안에서 유지 릴레이를 고정하세요." :
        starter ? "왼쪽 기동실 개방 · 유지 릴레이에는 보조 전력이 필요합니다." :
        "기동기와 펌프는 각각 2칸이 필요합니다. 왼쪽 기동실의 유지 릴레이를 확인하세요.";

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (action == Action.EmergencySocket)
        {
            if (connected)
            {
                cell.Attach(hand);
                Restore(Ready);
                return (true, Ready ? Goal : "셀 회수 · 배전이 초기화되었습니다.");
            }
            if (Ready) return (false, "이미 자체 발전 중입니다.");
            if (cell.transform.parent != hand) return (false, "셀을 가져오세요.");
            cell.Attach(socket);
            connected = true;
            return (true, Goal);
        }
        if (Ready || !connected) return (false, Goal);
        switch (action)
        {
            case Action.LatchStarter:
                if (latched) return (false, Goal);
                if (!starter || !bypass) return (false, "기동기와 보조 회로에 모두 전력이 필요합니다.");
                latched = true;
                break;
            case Action.PrimePump:
                if (primed) return (false, Goal);
                if (!pump || !latched) return (false, "왼쪽 유지 릴레이를 고정하고 보조 회로를 유지하세요.");
                primed = true;
                break;
            case Action.Starter:
            case Action.Bypass:
            case Action.PumpFeed:
                int change = Delta(action);
                if (Load + change > 3) return (false, $"전력 부족 · {change}칸 필요, {3-Load}칸 남음");
                if (action == Action.Starter) starter = !starter;
                else if (action == Action.PumpFeed) pump = !pump;
                else
                {
                    bypass = !bypass;
                    if (!bypass) latched = false;
                }
                break;
            default: return (false, Goal);
        }
        Ready = primed && starter && pump;
        Refresh();
        return (true, latched && pump && !primed ? "오른쪽 펌프실에서 예압 밸브를 여세요." : Goal);
    }

    private int Delta(Action action) => action switch
    {
        Action.Starter => starter ? -2 : 2,
        Action.PumpFeed => pump ? -PumpCost : PumpCost,
        _ => bypass ? -1 : 1
    };

    internal string Prompt(WorkshopDevice device)
    {
        if (Ready && device.Command != Action.EmergencyExit && !(connected && device.Command == Action.EmergencySocket))
            return "자체 발전 중";
        if (device.Command == Action.EmergencySocket && connected)
            return Ready ? "셀 회수" : "셀 회수 · 배전 초기화";
        if (connected && !Ready && device.Command is Action.Starter or Action.PumpFeed or Action.Bypass)
        {
            int change = Delta(device.Command);
            return $"{device.Label} {(change > 0 ? "켜기" : "끄기")} · {Load+change}/3{(Load+change > 3 ? " 초과" : "")}";
        }
        return device.Label;
    }

    internal void DrawHud()
    {
        float x = Screen.width - 276;
        GUI.Box(new Rect(x,46,260,30), Ready ? "비상 전원 복구 · 자체 발전" : $"비상 전력   {Load} / 3칸");
        if (Ready) return;
        GUI.Box(new Rect(x,78,260,30), $"기동기   {(starter ? "2칸" : latched ? "보조 운전" : "꺼짐")}");
        GUI.Box(new Rect(x,110,260,30), $"보조   {(bypass ? "1칸" : "꺼짐")}    릴레이   {(latched ? "고정" : "해제")}");
        GUI.Box(new Rect(x,142,260,30), $"펌프   {(pump ? PumpCost+"칸" : "꺼짐")}    예압   {(primed ? "완료" : "대기")}");
    }
}
