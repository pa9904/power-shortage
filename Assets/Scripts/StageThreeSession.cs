using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StageThreeSession : MonoBehaviour
{
    [SerializeField] private PowerCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private Transform entry;
    [SerializeField] private Transform hoistEntry;
    [SerializeField] private Transform finish;
    [SerializeField] private MaintenanceExit junctionExit;
    [SerializeField] private MaintenanceExit finalExit;
    [SerializeField] private PowerSocket westSocket;
    [SerializeField] private PowerSocket eastSocket;
    [SerializeField] private MaintenanceLift lift;

    private PrototypeWalk player;
    private PlayerInteraction interaction;
    private MaintenanceCheckpointStore store;
    private MaintenanceCheckpoint checkpoint;
    private double stageOneSeconds;
    private double stageTwoSeconds;
    private double playSeconds;
    private bool wasRunning;
    private bool saved;

    private void Start()
    {
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
        interaction.ExitUsed += AdvanceCheckpoint;
        store = new MaintenanceCheckpointStore(Application.persistentDataPath);
        store.Load(out checkpoint, out playSeconds, out stageOneSeconds, out stageTwoSeconds);
        if (checkpoint < MaintenanceCheckpoint.StageThreeStart)
        {
            checkpoint = MaintenanceCheckpoint.StageThreeStart;
            playSeconds = 0;
        }
        Restore();
        saved = true;
        SetControls(!finalExit.IsComplete);
    }

    private void OnDestroy()
    {
        if (interaction != null)
            interaction.ExitUsed -= AdvanceCheckpoint;
    }

    private void Update()
    {
        if (!finalExit.IsComplete && (transform.position.y < -2f || cell.transform.position.y < -2f
            || (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.R))))
            Restore();
    }

    private void LateUpdate()
    {
        bool running = !finalExit.IsComplete && Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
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
        lift.RestoreStop(false);
        var spawn = checkpoint switch
        {
            MaintenanceCheckpoint.StageThreeHoist => hoistEntry,
            MaintenanceCheckpoint.StageThreeComplete => finish,
            _ => entry
        };
        player.MoveToEntry(spawn);
        cell.AttachTo(hand);
        junctionExit.RestoreCompletion(checkpoint >= MaintenanceCheckpoint.StageThreeHoist);
        finalExit.RestoreCompletion(checkpoint == MaintenanceCheckpoint.StageThreeComplete);
        westSocket.RefreshPower();
        eastSocket.RefreshPower();
        Physics.SyncTransforms();
        interaction.ShowFeedback(checkpoint switch
        {
            MaintenanceCheckpoint.StageThreeHoist => "Cargo and personnel use separate routes. Prepare both before loading the cell.",
            MaintenanceCheckpoint.StageThreeComplete => "The facility is back online.",
            _ => "Release both service wings to open the center corridor."
        });
    }

    private void AdvanceCheckpoint(string message)
    {
        var previous = checkpoint;
        if (finalExit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageThreeComplete;
            SetControls(false);
        }
        else if (junctionExit.IsComplete)
        {
            checkpoint = MaintenanceCheckpoint.StageThreeHoist;
        }
        if (saved && checkpoint == previous)
            return;
        SaveResult();
        interaction.ShowFeedback(saved ? message + " Checkpoint saved." : message + " Save failed. Use the terminal again to retry.");
    }

    private void SaveResult() =>
        saved = store.TrySave(checkpoint, playSeconds, stageOneSeconds, stageTwoSeconds);

    private void SetControls(bool enabled)
    {
        player.enabled = enabled;
        interaction.enabled = enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void OnGUI()
    {
        string section = checkpoint == MaintenanceCheckpoint.StageThreeStart ? "1/2" : "2/2";
        GUI.Box(new Rect(Screen.width - 196f, 12f, 180f, 26f), $"Stage 3  {section}  |  {MaintenancePlaytest.FormatTime(playSeconds)}");
        if (!finalExit.IsComplete)
        {
            interaction.DrawTargetPrompt(cell.IsAt(hand));
            return;
        }

        float width = Mathf.Min(420f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, (Screen.height - 218f) / 2f, width, 218f), GUI.skin.box);
        GUILayout.Label("FACILITY ONLINE - CAMPAIGN CLEAR");
        GUILayout.Label($"Stage 1  {MaintenancePlaytest.FormatTime(stageOneSeconds)}");
        GUILayout.Label($"Stage 2  {MaintenancePlaytest.FormatTime(stageTwoSeconds)}");
        GUILayout.Label($"Stage 3  {MaintenancePlaytest.FormatTime(playSeconds)}");
        if (!saved)
        {
            GUILayout.Label("Save failed.");
            if (GUILayout.Button("Retry save", GUILayout.Height(30)))
                SaveResult();
        }
        else if (GUILayout.Button("Return to title", GUILayout.Height(30)))
        {
            SceneManager.LoadScene("MaintenanceDemo");
        }
        GUILayout.EndArea();
    }
}
