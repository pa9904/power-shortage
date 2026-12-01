using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StageTwoSession : MonoBehaviour
{
    [SerializeField] private PowerCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private Transform entry;
    [SerializeField] private Transform finish;
    [SerializeField] private MaintenanceExit exit;

    private PrototypeWalk player;
    private PlayerInteraction interaction;
    private MaintenanceCheckpointStore store;
    private double stageOneSeconds;
    private double playSeconds;
    private bool wasRunning;
    private bool saved;

    private void Start()
    {
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
        interaction.ExitUsed += FinishStage;
        store = new MaintenanceCheckpointStore(Application.persistentDataPath);
        store.Load(out var checkpoint, out var savedSeconds, out stageOneSeconds);
        saved = checkpoint == MaintenanceCheckpoint.StageTwoComplete;
        if (saved)
            playSeconds = savedSeconds;
        Restore(saved);
        SetControls(!saved);
    }

    private void OnDestroy()
    {
        if (interaction != null)
            interaction.ExitUsed -= FinishStage;
    }

    private void Update()
    {
        if (!exit.IsComplete && (transform.position.y < -2f || cell.transform.position.y < -2f
            || (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.R))))
            Restore(false);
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

    private void Restore(bool completed)
    {
        player.MoveToEntry(completed ? finish : entry);
        cell.AttachTo(hand);
        exit.RestoreCompletion(completed);
        Physics.SyncTransforms();
        interaction.ShowFeedback(completed ? "Relay station complete." : "Reach the far terminal with the cell. Check the lower passage.");
    }

    private void FinishStage(string message)
    {
        SetControls(false);
        SaveResult();
    }

    private void SaveResult() =>
        saved = store.TrySave(MaintenanceCheckpoint.StageTwoComplete, playSeconds, stageOneSeconds);

    private void SetControls(bool enabled)
    {
        player.enabled = enabled;
        interaction.enabled = enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(Screen.width - 196f, 12f, 180f, 26f), $"Stage 2  {MaintenancePlaytest.FormatTime(playSeconds)}");
        if (!exit.IsComplete)
        {
            if (Cursor.lockState == CursorLockMode.Locked && interaction.TryGetTarget(out var hit))
            {
                var control = hit.collider.GetComponentInParent<StageTwoControlLabel>();
                string prompt = control != null ? control.GetPrompt(cell.IsAt(hand)) : null;
                if (prompt == null && hit.collider.TryGetComponent<PowerCell>(out _))
                    prompt = "E  Take cell";
                if (prompt != null)
                    GUI.Box(new Rect((Screen.width - 300f) / 2, Screen.height / 2 + 18, 300, 26), prompt);
            }
            return;
        }

        float width = Mathf.Min(420f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, (Screen.height - 200f) / 2f, width, 200f), GUI.skin.box);
        GUILayout.Label("STAGE 2 CLEAR");
        GUILayout.Label($"Stage 1  {MaintenancePlaytest.FormatTime(stageOneSeconds)}");
        GUILayout.Label($"Stage 2  {MaintenancePlaytest.FormatTime(playSeconds)}");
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
