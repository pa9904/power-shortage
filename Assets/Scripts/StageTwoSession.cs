using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StageTwoSession : MonoBehaviour
{
    [SerializeField] private PowerCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private Transform entry;
    [SerializeField] private Transform liftEntry;
    [SerializeField] private Transform interlockEntry;
    [SerializeField] private Transform bridgeEntry;
    [SerializeField] private Transform finish;
    [SerializeField] private MaintenanceExit relayExit;
    [SerializeField] private MaintenanceExit liftExit;
    [SerializeField] private MaintenanceExit interlockExit;
    [SerializeField] private MaintenanceExit exit;
    [SerializeField] private MaintenanceLift lift;
    [SerializeField] private RotatingBridge bridge;
    [SerializeField] private PowerSocket interlockSocket;

    private PrototypeWalk player;
    private PlayerInteraction interaction;
    private MaintenanceCheckpointStore store;
    private CampaignPlaytestData playtestData;
    private StagePlaytest playtest;
    private double stageOneSeconds;
    private double playSeconds;
    private double checkpointSeconds;
    private bool wasRunning;
    private bool saved;
    private bool stageThreeSaveFailed;
    private bool resultsCopied;
    private MaintenanceCheckpoint checkpoint;
    private const int SectionCount = 4;

    private int CompletedSections => checkpoint switch
    {
        MaintenanceCheckpoint.StageTwoLift => 1,
        MaintenanceCheckpoint.StageTwoInterlock => 2,
        MaintenanceCheckpoint.StageTwoBridge => 3,
        MaintenanceCheckpoint.StageTwoBridgeComplete => SectionCount,
        _ => 0
    };

    private void Start()
    {
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
        interaction.ExitUsed += AdvanceCheckpoint;
        store = new MaintenanceCheckpointStore(Application.persistentDataPath);
        store.Load(out checkpoint, out var savedSeconds, out stageOneSeconds, out _, out playtestData);
        if (checkpoint < MaintenanceCheckpoint.StageTwoStart)
            checkpoint = MaintenanceCheckpoint.StageTwoStart;
        if (checkpoint == MaintenanceCheckpoint.StageTwoComplete)
            checkpoint = MaintenanceCheckpoint.StageTwoLift;
        if (checkpoint == MaintenanceCheckpoint.StageTwoExpandedComplete)
            checkpoint = MaintenanceCheckpoint.StageTwoBridge;
        if (checkpoint != MaintenanceCheckpoint.StageTwoStart)
            playSeconds = savedSeconds;
        checkpointSeconds = playSeconds;
        playtestData ??= new CampaignPlaytestData();
        playtest = new StagePlaytest(playtestData.stageTwoSplits, SectionCount, CompletedSections, checkpointSeconds);
        playtestData.stageTwoSplits = playtest.Splits;
        Restore();
        saved = exit.IsComplete;
        SetControls(!exit.IsComplete);
    }

    private void OnDestroy()
    {
        if (interaction != null)
            interaction.ExitUsed -= AdvanceCheckpoint;
    }

    private void Update()
    {
        if (exit.IsComplete)
            return;
        bool fell = transform.position.y < -2f || cell.transform.position.y < -2f;
        if (fell || (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.R)))
            ResetPuzzle(fell);
    }

    private void ResetPuzzle(bool fell)
    {
        playtest.RecordReset(fell);
        Restore();
    }

    private void LateUpdate()
    {
        bool running = !exit.IsComplete && Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
        if (running && wasRunning)
            playSeconds += Time.unscaledDeltaTime;
        wasRunning = running;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            wasRunning = false;
    }

    private void Restore()
    {
        lift.CancelTravel();
        bridge.CancelTravel();
        var spawn = checkpoint switch
        {
            MaintenanceCheckpoint.StageTwoLift => liftEntry,
            MaintenanceCheckpoint.StageTwoInterlock => interlockEntry,
            MaintenanceCheckpoint.StageTwoBridge => bridgeEntry,
            MaintenanceCheckpoint.StageTwoBridgeComplete => finish,
            _ => entry
        };
        player.MoveToEntry(spawn);
        cell.AttachTo(hand);
        relayExit.RestoreCompletion(checkpoint >= MaintenanceCheckpoint.StageTwoLift);
        liftExit.RestoreCompletion(checkpoint >= MaintenanceCheckpoint.StageTwoInterlock);
        interlockExit.RestoreCompletion(checkpoint >= MaintenanceCheckpoint.StageTwoBridge);
        exit.RestoreCompletion(checkpoint == MaintenanceCheckpoint.StageTwoBridgeComplete);
        lift.RestoreStop(false);
        interlockSocket.RefreshPower();
        Physics.SyncTransforms();
        interaction.ShowFeedback(checkpoint switch
        {
            MaintenanceCheckpoint.StageTwoLift => "Use the lift. Find the stair release on the upper deck.",
            MaintenanceCheckpoint.StageTwoInterlock => "One socket controls both doors. Check how they respond to power.",
            MaintenanceCheckpoint.StageTwoBridge => "Rotate the bridge to reach the east release, then cross to the north exit with the cell.",
            MaintenanceCheckpoint.StageTwoBridgeComplete => "Stage 2 complete.",
            _ => "Reach the far terminal with the cell. Check the lower passage."
        });
    }

    private void AdvanceCheckpoint(string message)
    {
        var previous = checkpoint;
        int section = CompletedSections;
        if (exit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageTwoBridgeComplete;
            SetControls(false);
        }
        else if (interlockExit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageTwoBridge;
        }
        else if (liftExit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageTwoInterlock;
        }
        else if (relayExit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageTwoLift;
        }
        if (saved && checkpoint == previous)
            return;
        if (checkpoint != previous)
        {
            checkpointSeconds = playSeconds;
            playtest.CompleteSection(section, checkpointSeconds);
        }
        SaveResult();
        interaction.ShowFeedback(saved ? message + " Checkpoint saved." : message + " Save failed. Use the terminal again to retry.");
    }

    private void SaveResult() =>
        saved = store.TrySave(checkpoint, checkpointSeconds, stageOneSeconds, playtest: playtestData);

    private void StartStageThree()
    {
        stageThreeSaveFailed = !store.TrySave(MaintenanceCheckpoint.StageThreeStart, 0, stageOneSeconds, playSeconds, playtestData);
        if (!stageThreeSaveFailed)
            SceneManager.LoadScene("StageThree");
    }

    private void SetControls(bool enabled)
    {
        player.enabled = enabled;
        interaction.enabled = enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void OnGUI()
    {
        string section = $"{Mathf.Min(CompletedSections + 1, SectionCount)}/{SectionCount}";
        GUI.Box(new Rect(Screen.width - 196f, 12f, 180f, 26f), $"Stage 2  {section}  |  {PlayTime.FormatTime(playSeconds)}");
        if (!exit.IsComplete)
        {
            interaction.DrawTargetPrompt(cell.IsAt(hand));
            return;
        }

        float width = Mathf.Min(420f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, (Screen.height - 232f) / 2f, width, 232f), GUI.skin.box);
        GUILayout.Label("STAGE 2 CLEAR");
        GUILayout.Label($"Stage 1  {PlayTime.FormatTime(stageOneSeconds)}");
        GUILayout.Label($"Stage 2  {PlayTime.FormatTime(playSeconds)}");
        if (GUILayout.Button(resultsCopied ? "Results copied" : "Copy playtest results", GUILayout.Height(30)))
        {
            GUIUtility.systemCopyBuffer = StagePlaytest.StageTwoReport(playtestData, stageOneSeconds, playSeconds);
            resultsCopied = true;
        }
        if (!saved)
        {
            GUILayout.Label("Save failed.");
            if (GUILayout.Button("Retry save", GUILayout.Height(30)))
                SaveResult();
        }
        else
        {
            if (GUILayout.Button("Start Stage 3", GUILayout.Height(30)))
                StartStageThree();
            if (stageThreeSaveFailed)
                GUILayout.Label("Could not save the start of Stage 3. Please try again.");
            if (GUILayout.Button("Return to title", GUILayout.Height(30)))
                SceneManager.LoadScene("MaintenanceDemo");
        }
        GUILayout.EndArea();
    }
}
