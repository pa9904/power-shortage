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
        int stageIndex = 0;
        while (stageIndex < stages.Length - 1 && stages[stageIndex].exit.IsComplete)
        {
            stageIndex++;
        }

        Stage stage = stages[stageIndex];
        lift.CancelTravel();
        player.MoveToEntry(stage.entry);
        if (stageIndex == 0)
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
            if (i >= stageIndex)
            {
                stages[i].exit.ResetPuzzle();
            }
        }

        Physics.SyncTransforms();
        interaction.ShowFeedback($"Reset to {stage.entry.name}.");
    }
}
