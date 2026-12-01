using UnityEngine;

public sealed class StageTwoControlLabel : MonoBehaviour
{
    [SerializeField] private string label;
    [SerializeField] private PowerSocket socket;

    internal string GetPrompt(bool carryingCell)
    {
        if (socket == null)
            return $"E  {label}";
        if (socket.IsTransferLocked)
            return $"{label}  |  Mechanism moving";
        if (socket.IsPowered)
            return $"E  {label}  |  Take cell";
        return carryingCell ? $"E  {label}  |  Insert cell" : $"{label}  |  Needs cell";
    }
}
