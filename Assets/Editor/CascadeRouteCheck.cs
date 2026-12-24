using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using State = System.ValueTuple<int, int>;

public static class CascadeRouteCheck
{
    [MenuItem("Tools/Power Shortage/Check Cascade Routes")]
    public static void Run()
    {
        // Walking within the live route is free. Only valve changes and transfers count.
        var queue = new Queue<State>();
        var incoming = new Dictionary<State, List<State>>();
        var paths = new Dictionary<State, (int steps, string moves)>();
        State start = (0, 0), finish = (0, 2);
        paths[start] = (0, "");
        incoming[start] = new List<State>();
        queue.Enqueue(start);
        int reached = 0;
        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            var (mask, phase) = state;
            void Connect(State next, string action)
            {
                if (!paths.ContainsKey(next))
                {
                    paths[next] = (paths[state].steps + 1, paths[state].moves + " " + action);
                    incoming[next] = new List<State>();
                    if (next != finish) queue.Enqueue(next);
                }
                incoming[next].Add(state);
            }

            int[] route = CascadeHall.Trace(mask, phase);
            int inlet = phase == 0 ? 0 : 3, outlet = phase == 0 ? 3 : 15;
            int expected = inlet, seen = 0;
            foreach (int node in route)
            {
                if (node != expected || node < 0 || node >= 16 || (seen & (1 << node)) != 0)
                    throw new InvalidOperationException($"Broken route at {node + 1} in {state}.");
                seen |= 1 << node;
                expected = node == outlet ? -1 : CascadeHall.Next(node, mask);
                if (node == outlet || !CascadeHall.Switchable(node)) continue;
                int changed = mask ^ (1 << node);
                if (Array.IndexOf(CascadeHall.Trace(changed, phase), node) < 0)
                    throw new InvalidOperationException($"Valve {node + 1} cuts off its own platform in {state}.");
                Connect((changed, phase), $"V{node + 1}");
            }
            if (expected != -1 && (seen & (1 << expected)) == 0)
                throw new InvalidOperationException($"Route stops before {expected + 1} in {state}.");
            reached |= seen;
            for (int node = 0; node < 16; node++)
            {
                int next = CascadeHall.Next(node, mask);
                if (next == -1) continue;
                if (next < 0 || next >= 16 || Math.Abs(node / 4 - next / 4) + Math.Abs(node % 4 - next % 4) != 1)
                    throw new InvalidOperationException($"Invalid link {node + 1} to {next + 1} in {state}.");
            }
            bool canSend = route[route.Length - 1] == outlet &&
                (phase == 0 || (Array.IndexOf(route, 0) >= 0 && Array.IndexOf(route, 12) >= 0));
            if (canSend != CascadeHall.CanSend(route, phase))
                throw new InvalidOperationException($"Transfer rule mismatch in {state}.");
            if (canSend) Connect(phase == 0 ? (mask, 1) : finish, $"send-{outlet + 1}");
        }
        if (!paths.TryGetValue(finish, out var best)) throw new InvalidOperationException("No complete transfer route.");
        if (reached != 0xffff) throw new InvalidOperationException($"Unreachable platforms, mask {0xffff ^ reached:X4}.");

        // Transfers are irreversible. Every reachable valve setting must still allow completion.
        var stranded = new HashSet<State>(paths.Keys);
        queue.Enqueue(finish);
        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            if (!stranded.Remove(state)) continue;
            foreach (var previous in incoming[state]) queue.Enqueue(previous);
        }
        foreach (var state in stranded) throw new InvalidOperationException($"No exit from (mask, phase) {state}.");
        Debug.Log($"CASCADE_ROUTES_PASS {paths.Count - 1} active states, shortest {best.steps} actions.{best.moves}");
    }
}
