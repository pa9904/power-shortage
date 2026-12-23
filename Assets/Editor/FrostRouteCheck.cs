using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class FrostRouteCheck
{
    [MenuItem("Tools/Power Shortage/Check Frost Routes")]
    public static void Run()
    {
        int[] docks = { FrostHall.StartDock, FrostHall.FirstDock, FrostHall.SecondDock, FrostHall.ExitDock };
        var directions = new[] { Vector2Int.up, Vector2Int.left, Vector2Int.down, Vector2Int.right };
        int stops = 0, moves = 0;
        for (int phase = 0; phase < 3; phase++)
        {
            int start = docks[phase], goal = docks[phase + 1];
            if (FrostHall.Blocked(start,phase)) throw new InvalidOperationException($"Blocked start {start}");
            var reachable = new HashSet<int> { start };
            var queue = new Queue<int>();
            queue.Enqueue(start);
            var incoming = new Dictionary<int,List<int>>();
            // Include leaving the goal without turning on the cooler.
            while (queue.Count > 0)
            {
                int from = queue.Dequeue();
                foreach (var direction in directions)
                {
                    int to = FrostHall.Stop(from,direction,phase);
                    if (to == from) continue;
                    if (reachable.Add(to)) queue.Enqueue(to);
                    if (!incoming.ContainsKey(to)) incoming[to] = new List<int>();
                    incoming[to].Add(from);
                    moves++;
                }
            }
            for (int i = phase + 2; i < docks.Length; i++)
                if (reachable.Contains(docks[i])) throw new InvalidOperationException($"Premature dock {docks[i]} in phase {phase}");
            stops += reachable.Count;
            // Reverse search reveals any reachable stop from which the next dock is lost.
            queue.Enqueue(goal);
            while (queue.Count > 0)
            {
                int to = queue.Dequeue();
                if (!reachable.Remove(to) || !incoming.TryGetValue(to,out var sources)) continue;
                foreach (int from in sources) queue.Enqueue(from);
            }
            if (reachable.Count != 0)
                throw new InvalidOperationException($"Cannot reach {goal} from {string.Join(", ",reachable)} in phase {phase}");
        }
        Debug.Log($"FROST_ROUTES_PASS {stops} stops, {moves} moves");
    }
}
