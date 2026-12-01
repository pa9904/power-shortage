using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MaintenanceReset))]
public sealed class MaintenanceCheckpointSession : MonoBehaviour
{
    private MaintenanceCheckpointStore store;
    private MaintenanceCheckpointStore.ReadStatus status;
    private MaintenanceCheckpoint lastSaved;
    private MaintenanceReset reset;
    private PrototypeWalk player;
    private PlayerInteraction interaction;
    private bool showMenu = true;
    private bool confirmNewGame;
    private string menuMessage;
    private double playSeconds;
    private bool timerFinished;
    private bool timerWasRunning;
    private MaintenancePlaytest playtest;
    private string playtestReport;
    private bool endingOpen;

    private bool HasCheckpoint => status == MaintenanceCheckpointStore.ReadStatus.Ready
        || status == MaintenanceCheckpointStore.ReadStatus.Recovered;

    private void Start()
    {
        reset = GetComponent<MaintenanceReset>();
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
        interaction.ExitUsed += SaveCheckpoint;
        reset.ResetUsed += RecordReset;
        store = new MaintenanceCheckpointStore(Application.persistentDataPath);
        status = store.Load(out lastSaved, out playSeconds);

        SetPlayerEnabled(false);
    }

    private void LateUpdate()
    {
        bool timerRunning = !showMenu && !timerFinished && Application.isFocused
            && Cursor.lockState == CursorLockMode.Locked;
        if (timerRunning && timerWasRunning)
        {
            playSeconds += Time.unscaledDeltaTime;
        }
        timerWasRunning = timerRunning;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            timerWasRunning = false;
        }
    }

    private void OnDestroy()
    {
        if (interaction != null)
        {
            interaction.ExitUsed -= SaveCheckpoint;
        }
        if (reset != null)
        {
            reset.ResetUsed -= RecordReset;
        }
    }

    private void OnGUI()
    {
        if (!showMenu)
        {
            GUI.Box(new Rect(Screen.width - 196f, 12f, 180f, 26f), $"Stage 1  {MaintenancePlaytest.FormatTime(playSeconds)}");
            if (playtestReport != null)
            {
                DrawPlaytestReport();
            }
            if (endingOpen)
            {
                DrawEnding();
            }
            return;
        }

        float width = Mathf.Min(420f, Screen.width - 24f);
        var bounds = new Rect((Screen.width - width) / 2f, (Screen.height - 230f) / 2f, width, 230f);
        GUILayout.BeginArea(bounds, GUI.skin.box);
        GUILayout.Label("POWER SHORTAGE");
        GUILayout.Space(12f);
        if (confirmNewGame)
        {
            GUILayout.Label("Starting over will replace your saved progress.");
            if (GUILayout.Button("Start over", GUILayout.Height(32)))
            {
                StartNewGame();
            }
            if (GUILayout.Button("Back", GUILayout.Height(32)))
            {
                confirmNewGame = false;
                menuMessage = null;
            }
        }
        else
        {
            GUILayout.Label(CheckpointLabel());
            GUI.enabled = HasCheckpoint;
            if (GUILayout.Button("Continue", GUILayout.Height(32)))
            {
                ContinueGame();
            }
            GUI.enabled = true;
            if (GUILayout.Button("New Game", GUILayout.Height(32)))
            {
                if (status == MaintenanceCheckpointStore.ReadStatus.Missing)
                {
                    StartNewGame();
                }
                else
                {
                    confirmNewGame = true;
                }
            }
        }

        if (!string.IsNullOrEmpty(menuMessage))
        {
            GUILayout.Label(menuMessage);
        }
        GUILayout.EndArea();
    }

    private void DrawPlaytestReport()
    {
        float width = Mathf.Min(420f, Screen.width - 24f);
        var bounds = new Rect((Screen.width - width) / 2f, (Screen.height - 198f) / 2f, width, 198f);
        GUILayout.BeginArea(bounds, GUI.skin.box);
        GUILayout.Label(playtestReport);
        if (GUILayout.Button("Copy results", GUILayout.Height(30)))
        {
            GUIUtility.systemCopyBuffer = playtestReport;
        }
        if (GUILayout.Button("Close", GUILayout.Height(30)))
        {
            playtestReport = null;
            SetPlayerEnabled(true);
        }
        GUILayout.EndArea();
    }

    private string CheckpointLabel() => status switch
    {
        MaintenanceCheckpointStore.ReadStatus.Ready => $"Checkpoint: {LocationLabel()}",
        MaintenanceCheckpointStore.ReadStatus.Recovered => $"Backup checkpoint: {LocationLabel()}",
        MaintenanceCheckpointStore.ReadStatus.Invalid => "The saved checkpoint could not be read.",
        MaintenanceCheckpointStore.ReadStatus.Unsupported => "This save uses a different game version.",
        MaintenanceCheckpointStore.ReadStatus.Unavailable => "The save folder could not be accessed.",
        _ => "No checkpoint yet."
    };

    private void DrawEnding()
    {
        float width = Mathf.Min(420f, Screen.width - 24f);
        var bounds = new Rect((Screen.width - width) / 2f, (Screen.height - 200f) / 2f, width, 200f);
        GUILayout.BeginArea(bounds, GUI.skin.box);
        GUILayout.Label("ESCAPED - STAGE 1 CLEAR");
        GUILayout.Label($"Stage 1 time {MaintenancePlaytest.FormatTime(playSeconds)}");
        if (lastSaved != MaintenanceCheckpoint.Escaped)
        {
            GUILayout.Label("Save failed. Close this panel and use the exit terminal again.");
        }
        else if (GUILayout.Button("Start Stage 2", GUILayout.Height(30)))
        {
            StartStageTwo();
        }
        if (!string.IsNullOrEmpty(menuMessage))
        {
            GUILayout.Label(menuMessage);
        }
        if (GUILayout.Button("Close", GUILayout.Height(30)))
        {
            endingOpen = false;
            SetPlayerEnabled(true);
        }
        GUILayout.EndArea();
    }

    private string LocationLabel() => lastSaved switch
    {
        MaintenanceCheckpoint.LiftEntrance => "Lift entrance",
        MaintenanceCheckpoint.LogisticsDoor => "Logistics door",
        MaintenanceCheckpoint.Receiving => "Receiving bay",
        MaintenanceCheckpoint.CoolingEntrance => "Cooling entrance",
        MaintenanceCheckpoint.CentralEntrance => "Central control entrance",
        MaintenanceCheckpoint.EmergencyExit => "Emergency exit entrance",
        MaintenanceCheckpoint.Escaped => "Surface",
        MaintenanceCheckpoint.StageTwoStart => "Stage 2 - relay station",
        MaintenanceCheckpoint.StageTwoComplete or MaintenanceCheckpoint.StageTwoLift => "Stage 2 - lift bay",
        MaintenanceCheckpoint.StageTwoInterlock => "Stage 2 - interlock",
        MaintenanceCheckpoint.StageTwoExpandedComplete => "Stage 2 clear",
        MaintenanceCheckpoint.StageThreeStart => "Stage 3 - generator",
        MaintenanceCheckpoint.StageThreeHoist => "Stage 3 - hoist bay",
        MaintenanceCheckpoint.StageThreeComplete => "Campaign clear",
        _ => "Maintenance entrance"
    };

    private void ContinueGame()
    {
        if (HasCheckpoint)
        {
            if (lastSaved >= MaintenanceCheckpoint.StageThreeStart)
                SceneManager.LoadScene("StageThree");
            else if (lastSaved >= MaintenanceCheckpoint.StageTwoStart)
                SceneManager.LoadScene("StageTwo");
            else
                BeginPlay(lastSaved);
        }
    }

    private void StartStageTwo()
    {
        if (store.TrySave(MaintenanceCheckpoint.StageTwoStart, 0, playSeconds))
        {
            SceneManager.LoadScene("StageTwo");
        }
        else
        {
            menuMessage = "Could not save the start of Stage 2. Please try again.";
        }
    }

    private void StartNewGame()
    {
        if (status != MaintenanceCheckpointStore.ReadStatus.Missing && !store.TryClear())
        {
            menuMessage = "Could not clear the existing checkpoint.";
            return;
        }

        lastSaved = MaintenanceCheckpoint.Start;
        playSeconds = 0;
        playtest = new MaintenancePlaytest();
        BeginPlay(lastSaved);
    }

    private void BeginPlay(MaintenanceCheckpoint checkpoint)
    {
        reset.RestoreCheckpoint(checkpoint);
        timerFinished = checkpoint == MaintenanceCheckpoint.Escaped;
        endingOpen = timerFinished;
        showMenu = false;
        SetPlayerEnabled(!endingOpen);
    }

    private void SetPlayerEnabled(bool enabled)
    {
        reset.enabled = enabled;
        player.enabled = enabled;
        interaction.enabled = enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void RecordReset(MaintenanceCheckpoint checkpoint, bool automatic) =>
        playtest?.RecordReset(checkpoint, automatic);

    private void SaveCheckpoint(string completionMessage)
    {
        MaintenanceCheckpoint checkpoint = reset.CurrentCheckpoint;
        if (checkpoint == MaintenanceCheckpoint.Escaped && !timerFinished)
        {
            timerFinished = true;
            endingOpen = true;
            SetPlayerEnabled(false);
        }

        if (playtest != null && playtest.RecordCompletion(checkpoint, playSeconds))
        {
            playtestReport = playtest.FormatReport();
            SetPlayerEnabled(false);
        }

        if ((int)checkpoint <= (int)lastSaved)
        {
            return;
        }

        if (store.TrySave(checkpoint, playSeconds))
        {
            lastSaved = checkpoint;
            interaction.ShowFeedback(completionMessage + " Checkpoint saved.");
        }
        else
        {
            interaction.ShowFeedback(completionMessage + " Save failed. Use this panel again to retry.");
        }
    }
}
