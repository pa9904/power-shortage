using UnityEngine;

public abstract class PuzzleMachine : MonoBehaviour
{
    internal abstract bool RouteReady { get; }
    internal abstract void Restore(bool completed);
}
