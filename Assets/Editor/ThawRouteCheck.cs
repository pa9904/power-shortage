using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ThawRouteCheck
{
    private const int Platforms = 9;
    private const int Exit = 8 + 2 * Platforms;

    [MenuItem("Tools/Power Shortage/Check Thaw Routes")]
    public static void Run()
    {
        // Each heat setting has its own copy of the nine platforms.
        var queue = new Queue<int>();
        var incoming = new Dictionary<int, List<int>> { [0] = new List<int>() };
        var visited = new HashSet<int>();
        var steps = new int[3 * Platforms];
        var pumps = new int[3 * Platforms];
        queue.Enqueue(0);
        while (queue.Count > 0)
        {
            int state = queue.Dequeue();
            int platform = state % Platforms, hot = state / Platforms;
            visited.Add(platform);

            void Connect(int next)
            {
                if (!incoming.ContainsKey(next))
                {
                    incoming[next] = new List<int>();
                    steps[next] = steps[state] + 1;
                    pumps[next] = pumps[state] + (next / Platforms != hot ? 1 : 0);
                    queue.Enqueue(next);
                }
                incoming[next].Add(state);
            }

            for (int edge = 0; edge < 12; edge++)
            {
                if (!ThawHall.Open(edge, hot)) continue;
                int a = ThawHall.From(edge), b = ThawHall.To(edge);
                if (platform == a) Connect(b + hot * Platforms);
                if (platform == b) Connect(a + hot * Platforms);
            }
            int swap = ThawHall.Swap(platform, hot);
            if (swap >= 0) Connect(platform + swap * Platforms);
        }
        if (!incoming.ContainsKey(Exit)) throw new InvalidOperationException("No route to the heated exit.");
        if (visited.Count != Platforms) throw new InvalidOperationException($"Only {visited.Count} platforms reachable.");

        // Walk backwards from the exit to detect traps even if a pump becomes one-way.
        var stranded = new HashSet<int>(incoming.Keys);
        queue.Enqueue(Exit);
        while (queue.Count > 0)
        {
            int state = queue.Dequeue();
            if (!stranded.Remove(state)) continue;
            foreach (int previous in incoming[state]) queue.Enqueue(previous);
        }
        foreach (int state in stranded)
            throw new InvalidOperationException($"No exit from platform {state % Platforms}, hot {state / Platforms}.");

        Debug.Log($"THAW_ROUTES_PASS {incoming.Count} states, {visited.Count} platforms, shortest route {steps[Exit]} actions including {pumps[Exit]} swaps.");
    }
}
