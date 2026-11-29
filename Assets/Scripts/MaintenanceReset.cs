using System;
using UnityEngine;

[RequireComponent(typeof(PrototypeWalk), typeof(PlayerInteraction))]
public sealed class MaintenanceReset : MonoBehaviour
{
    [Serializable]
    private sealed class Stage
    {
        public Transform entry;
        public PowerSocket socket;
        public MaintenanceExit exit;
        public bool liftAtUpperStop;
    }

    [SerializeField] private PowerCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private MaintenanceLift lift;
    [SerializeField] private MaintenanceLift centralLift;
    [SerializeField] private MaintenanceLift emergencyLift;
    [SerializeField] private Stage[] stages;
    [SerializeField] private Transform completionEntry;
    [SerializeField] private float recoveryHeight = -2f;

    private PrototypeWalk player;
    private PlayerInteraction interaction;
    internal event Action<MaintenanceCheckpoint, bool> ResetUsed;

    private void Awake()
    {
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
    }

    private void Update()
    {
        bool resetPressed = Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.R);
        bool fell = transform.position.y < recoveryHeight || cell.transform.position.y < recoveryHeight;
        if (resetPressed || fell)
        {
            ResetCurrentPuzzle(fell);
        }
    }

    public void ResetCurrentPuzzle() => ResetCurrentPuzzle(false);

    private void ResetCurrentPuzzle(bool automatic)
    {
        MaintenanceCheckpoint checkpoint = CurrentCheckpoint;
        int completedCount = Math.Min((int)checkpoint, stages.Length - 1);
        Stage stage = stages[completedCount];
        RestoreWorld(completedCount, stage, stage.entry);
        interaction.ShowFeedback($"Reset to {stage.entry.name}.");
        ResetUsed?.Invoke(checkpoint, automatic);
    }

    internal MaintenanceCheckpoint CurrentCheckpoint
    {
        get
        {
            int completedCount = 0;
            while (completedCount < stages.Length && stages[completedCount].exit.IsComplete)
            {
                completedCount++;
            }
            return (MaintenanceCheckpoint)completedCount;
        }
    }

    internal void RestoreCheckpoint(MaintenanceCheckpoint checkpoint)
    {
        int completedCount = (int)checkpoint;
        Stage stage = stages[Math.Min(completedCount, stages.Length - 1)];
        Transform entry = completedCount == stages.Length ? completionEntry : stage.entry;
        RestoreWorld(completedCount, stage, entry);
        interaction.ShowFeedback(checkpoint == MaintenanceCheckpoint.Start
            ? "Bring the power cell to the green exit panel."
            : $"Resumed at {entry.name}.");
    }

    private void RestoreWorld(int completedCount, Stage stage, Transform entry)
    {
        lift.CancelTravel();
        centralLift.CancelTravel();
        emergencyLift.CancelTravel();
        player.MoveToEntry(entry);
        if (completedCount == 0)
        {
            cell.ReturnToPedestal();
        }
        else
        {
            cell.AttachTo(hand);
        }

        lift.RestoreStop(stage.liftAtUpperStop);
        centralLift.RestoreStop(false);
        emergencyLift.RestoreStop(completedCount == stages.Length);
        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].socket.RefreshPower();
            stages[i].exit.RestoreCompletion(i < completedCount);
        }

        Physics.SyncTransforms();
    }
}
