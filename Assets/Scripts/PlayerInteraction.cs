using System;
using UnityEngine;

public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private Transform hand;
    [SerializeField] private float reach = 2.25f;
    private string message = "Bring the power cell to the green exit panel.";
    public event Action<string> ExitUsed;

    private void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16, 38, Screen.width - 32, 28), message);
    }

    public void ShowFeedback(string text)
    {
        message = text;
    }

    public bool Interact()
    {
        if (!TryGetTarget(out var hit))
        {
            return false;
        }

        var powerControl = hit.collider.GetComponentInParent<CentralPowerControl>();
        if (powerControl != null)
        {
            var result = powerControl.Use();
            message = result.feedback;
            return result.accepted;
        }

        var reserveControl = hit.collider.GetComponentInParent<EmergencyReserveControl>();
        if (reserveControl != null)
        {
            var result = reserveControl.Use();
            message = result.feedback;
            return result.accepted;
        }

        var galleryRelease = hit.collider.GetComponentInParent<MaintenanceGallery>();
        if (galleryRelease != null)
        {
            var result = galleryRelease.ReleaseLogistics();
            message = result.feedback;
            return result.accepted;
        }

        var latch = hit.collider.GetComponentInParent<ManualLatch>();
        if (latch != null)
        {
            latch.Open();
            message = latch.OpenedMessage;
            return true;
        }

        var carriedCell = hand.GetComponentInChildren<PowerCell>();
        var exit = hit.collider.GetComponentInParent<MaintenanceExit>();
        if (exit != null)
        {
            bool completed = exit.TryComplete(carriedCell);
            message = exit.Feedback;
            if (completed && carriedCell != null)
            {
                ExitUsed?.Invoke(exit.Feedback);
            }
            return completed;
        }

        var bridge = hit.collider.GetComponent<RotatingBridge>();
        if (bridge != null)
        {
            var result = bridge.Turn(GetComponent<PrototypeWalk>());
            message = result.feedback;
            return result.accepted;
        }

        var lift = hit.collider.GetComponent<MaintenanceLift>();
        if (lift != null)
        {
            var result = lift.TryStart(GetComponent<PrototypeWalk>());
            message = result switch
            {
                MaintenanceLift.StartResult.NeedsPower => lift.NoPowerFeedback,
                MaintenanceLift.StartResult.BoardFirst => "Board the lift before using the yellow button.",
                _ => "Wait for the lift to stop before removing the cell."
            };
            return result == MaintenanceLift.StartResult.Started;
        }

        var socket = hit.collider.GetComponentInParent<PowerSocket>();
        if (socket != null)
        {
            if (socket.IsTransferLocked)
            {
                message = "Wait for the device to stop before removing the cell.";
                return false;
            }

            var cell = carriedCell != null ? carriedCell : socket.GetComponentInChildren<PowerCell>();
            return cell != null && socket.TryTransfer(cell, hand);
        }

        var conveyorControl = hit.collider.GetComponent<ConveyorControl>();
        if (conveyorControl != null)
        {
            var result = conveyorControl.Use(carriedCell);
            message = result.feedback;
            return result.accepted;
        }

        var pumpControl = hit.collider.GetComponent<PumpControl>();
        if (pumpControl != null)
        {
            var result = pumpControl.Use();
            message = result.feedback;
            return result.accepted;
        }

        var exchangerControl = hit.collider.GetComponent<HeatExchangerControl>();
        if (exchangerControl != null)
        {
            var result = exchangerControl.Use(GetComponent<PrototypeWalk>());
            message = result.feedback;
            return result.accepted;
        }

        var looseCell = hit.collider.GetComponentInParent<PowerCell>();
        if (carriedCell != null || looseCell == null || !looseCell.IsLoose)
        {
            return false;
        }

        looseCell.AttachTo(hand);
        return true;
    }

    internal bool TryGetTarget(out RaycastHit hit)
    {
        Ray ray = view.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        return Physics.Raycast(ray, out hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    internal void DrawTargetPrompt(bool carryingCell)
    {
        if (Cursor.lockState != CursorLockMode.Locked || !TryGetTarget(out var hit))
            return;
        var control = hit.collider.GetComponentInParent<PuzzleControlLabel>();
        string prompt = control != null ? control.GetPrompt(carryingCell) : null;
        if (prompt == null && hit.collider.TryGetComponent<PowerCell>(out _))
            prompt = "E  Take cell";
        if (prompt != null)
            GUI.Box(new Rect((Screen.width - 300f) / 2, Screen.height / 2 + 18, 300, 26), prompt);
    }
}
