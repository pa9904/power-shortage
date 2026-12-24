using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using State = System.ValueTuple<int, int, int, int, int>;

public static class ManifoldRouteCheck
{
    // Copy the lane values into the key so identical layouts share a graph node.
    private static State Key(int[] lanes, int deck, int phase) =>
        (lanes[0], lanes[1], lanes[2], deck, phase);

    [MenuItem("Tools/Power Shortage/Check Manifold Routes")]
    public static void Run()
    {
        var start = Key(ManifoldHall.StartLanes(), 0, 0);
        var queue = new Queue<State>();
        var incoming = new Dictionary<State, List<State>> { [start] = new List<State>() };
        var paths = new Dictionary<State, (int steps, int count, string route)> { [start] = (0, 1, "") };
        State? exit = null;
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            var (a, b, c, deck, phase) = state;
            int[] lanes = { a, b, c };
            var path = paths[state];
            bool locked = phase == 2 && ManifoldHall.Aligned(lanes);
            if (locked && deck == 2) exit = state;

            void Connect(State next, string action)
            {
                if (!paths.TryGetValue(next, out var known))
                {
                    incoming[next] = new List<State>();
                    paths[next] = (path.steps + 1, path.count, path.route + " " + action);
                    queue.Enqueue(next);
                }
                else if (known.steps == path.steps + 1)
                    paths[next] = (known.steps, known.count + path.count, known.route);
                incoming[next].Add(state);
            }

            for (int direction = -1; direction <= 1; direction += 2)
            {
                int other = deck + direction;
                if (other >= 0 && other < lanes.Length && lanes[other] == lanes[deck])
                    Connect(Key(lanes, other, phase), $"walk-{(char)('A' + other)}");
                if (locked) continue;
                int[] shifted = ManifoldHall.Shift(lanes, deck, direction, phase);
                if (shifted != null)
                    Connect(Key(shifted, deck, phase), $"{(char)('A' + deck)}{(direction < 0 ? '<' : '>')}");
            }
            if (phase < 2 && (deck == phase || deck == phase + 1) && ManifoldHall.CanOpen(lanes, phase))
                Connect(Key(lanes, deck, phase + 1), phase == 0 ? "supply" : "return");
        }
        if (!exit.HasValue) throw new InvalidOperationException("No route to the manifold exit.");

        // Opening a valve cannot be undone. Search backwards through all incoming moves.
        var stranded = new HashSet<State>(paths.Keys);
        queue.Enqueue(exit.Value);
        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            if (!stranded.Remove(state)) continue;
            foreach (var previous in incoming[state]) queue.Enqueue(previous);
        }
        foreach (var state in stranded)
            throw new InvalidOperationException($"No exit from (A, B, C, deck, phase) = {state}.");

        var best = paths[exit.Value];
        Debug.Log($"MANIFOLD_ROUTES_PASS {paths.Count} states, {best.count} shortest routes of {best.steps} actions.{best.route}");
    }
}
