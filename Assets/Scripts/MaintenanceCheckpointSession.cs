using UnityEngine;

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

    private bool HasCheckpoint => status == MaintenanceCheckpointStore.ReadStatus.Ready
        || status == MaintenanceCheckpointStore.ReadStatus.Recovered;

    private void Start()
    {
        reset = GetComponent<MaintenanceReset>();
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
        interaction.ExitUsed += SaveCheckpoint;
        store = new MaintenanceCheckpointStore(Application.persistentDataPath);
        status = store.Load(out lastSaved);

        reset.enabled = false;
        player.enabled = false;
        interaction.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDestroy()
    {
        if (interaction != null)
        {
            interaction.ExitUsed -= SaveCheckpoint;
        }
    }

    private void OnGUI()
    {
        if (!showMenu)
        {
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

    private string CheckpointLabel() => status switch
    {
        MaintenanceCheckpointStore.ReadStatus.Ready => $"Checkpoint: {LocationLabel()}",
        MaintenanceCheckpointStore.ReadStatus.Recovered => $"Backup checkpoint: {LocationLabel()}",
        MaintenanceCheckpointStore.ReadStatus.Invalid => "The saved checkpoint could not be read.",
        MaintenanceCheckpointStore.ReadStatus.Unsupported => "This save uses a different game version.",
        MaintenanceCheckpointStore.ReadStatus.Unavailable => "The save folder could not be accessed.",
        _ => "No checkpoint yet."
    };

    private string LocationLabel() => lastSaved switch
    {
        MaintenanceCheckpoint.LiftEntrance => "Lift entrance",
        MaintenanceCheckpoint.LogisticsDoor => "Logistics door",
        MaintenanceCheckpoint.Receiving => "Receiving bay",
        _ => "Maintenance entrance"
    };

    private void ContinueGame()
    {
        if (HasCheckpoint)
        {
            BeginPlay(lastSaved);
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
        BeginPlay(lastSaved);
    }

    private void BeginPlay(MaintenanceCheckpoint checkpoint)
    {
        reset.RestoreCheckpoint(checkpoint);
        showMenu = false;
        reset.enabled = true;
        player.enabled = true;
        interaction.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void SaveCheckpoint(string completionMessage)
    {
        MaintenanceCheckpoint checkpoint = reset.CurrentCheckpoint;
        if ((int)checkpoint <= (int)lastSaved)
        {
            return;
        }

        if (store.TrySave(checkpoint))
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
