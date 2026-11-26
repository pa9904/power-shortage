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
    [SerializeField] private Stage[] stages;
    [SerializeField] private Transform receivingEntry;
    [SerializeField] private float recoveryHeight = -2f;

    private PrototypeWalk player;
    private PlayerInteraction interaction;

    private void Awake()
    {
        player = GetComponent<PrototypeWalk>();
        interaction = GetComponent<PlayerInteraction>();
    }

    private void Update()
    {
        bool resetPressed = Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.R);
        if (resetPressed || transform.position.y < recoveryHeight || cell.transform.position.y < recoveryHeight)
        {
            ResetCurrentPuzzle();
        }
    }

    public void ResetCurrentPuzzle()
    {
        int completedCount = Math.Min((int)CurrentCheckpoint, stages.Length - 1);
        Stage stage = stages[completedCount];
        RestoreWorld(completedCount, stage, stage.entry);
        interaction.ShowFeedback($"Reset to {stage.entry.name}.");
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
        Transform entry = checkpoint == MaintenanceCheckpoint.Receiving ? receivingEntry : stage.entry;
        RestoreWorld(completedCount, stage, entry);
        interaction.ShowFeedback(checkpoint == MaintenanceCheckpoint.Start
            ? "Bring the power cell to the green exit panel."
            : $"Resumed at {entry.name}.");
    }

    private void RestoreWorld(int completedCount, Stage stage, Transform entry)
    {
        lift.CancelTravel();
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
        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].socket.RefreshPower();
            stages[i].exit.RestoreCompletion(i < completedCount);
        }

        Physics.SyncTransforms();
    }
}
