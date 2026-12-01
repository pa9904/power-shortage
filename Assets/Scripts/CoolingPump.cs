using UnityEngine;

public sealed class CoolingPump : PuzzleMachine
{
    private enum State { Wet, Draining, Drained, Isolated, Refilling }

    [SerializeField] private PowerSocket socket;
    [SerializeField] private Transform water;
    [SerializeField] private Transform gauge;
    [SerializeField] private GameObject floodGate;
    [SerializeField, Min(0.1f)] private float drainTime = 2.4f;
    [SerializeField, Min(0.1f)] private float refillTime = 2f;
    [SerializeField] private string isolatedMessage = "Valve locked. Return upstairs for the cell, then carry it through the dry passage.";

    private State state;
    private float level = 1f;
    private Vector3 fullWaterScale;
    private Vector3 fullWaterPosition;
    private Vector3 fullGaugeScale;
    private Vector3 fullGaugePosition;

    internal override bool RouteReady => state == State.Isolated;

    private void Awake()
    {
        fullWaterScale = water.localScale;
        fullWaterPosition = water.localPosition;
        fullGaugeScale = gauge.localScale;
        fullGaugePosition = gauge.localPosition;
    }

    internal (bool accepted, string feedback) TryDrain()
    {
        if (state == State.Isolated)
        {
            return (false, "The drain valve is locked. The lower passage stays dry.");
        }
        if (!socket.IsPowered)
        {
            return (false, "Install the cell in the blue pump socket.");
        }
        if (state == State.Drained || state == State.Draining)
        {
            return (false, "Use the lower stairs once the flood gate opens.");
        }

        state = State.Draining;
        return (true, "Draining the passage. Leave the cell in the pump until the valve is locked.");
    }

    internal (bool accepted, string feedback) TryIsolate()
    {
        if (state == State.Isolated)
        {
            return (false, "The valve is already locked.");
        }
        if (state != State.Drained || !socket.IsPowered)
        {
            return (false, "Drain the passage with the pump before locking the valve.");
        }

        state = State.Isolated;
        return (true, isolatedMessage);
    }

    private void Update()
    {
        if ((state == State.Draining || state == State.Drained) && !socket.IsPowered)
        {
            state = State.Refilling;
            floodGate.SetActive(true);
        }

        if (state == State.Draining)
        {
            SetLevel(Mathf.MoveTowards(level, 0f, Time.deltaTime / drainTime));
            if (level == 0f)
            {
                state = State.Drained;
                floodGate.SetActive(false);
            }
        }
        else if (state == State.Refilling)
        {
            SetLevel(Mathf.MoveTowards(level, 1f, Time.deltaTime / refillTime));
            if (level == 1f)
            {
                state = State.Wet;
            }
        }
    }

    internal override void Restore(bool completed)
    {
        state = completed ? State.Isolated : State.Wet;
        SetLevel(completed ? 0f : 1f);
        floodGate.SetActive(!completed);
    }

    private void SetLevel(float value)
    {
        level = value;
        SetHeight(water, fullWaterScale, fullWaterPosition);
        SetHeight(gauge, fullGaugeScale, fullGaugePosition);

        void SetHeight(Transform target, Vector3 originalScale, Vector3 originalPosition)
        {
            float height = Mathf.Lerp(0.035f, originalScale.y, level);
            target.localScale = new Vector3(originalScale.x, height, originalScale.z);
            target.localPosition = originalPosition + Vector3.up * ((height - originalScale.y) / 2f);
        }
    }
}
