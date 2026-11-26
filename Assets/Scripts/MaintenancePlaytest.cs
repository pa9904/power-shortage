using System;
using System.Text;

internal sealed class MaintenancePlaytest
{
    private static readonly string[] PuzzleNames = { "Shutter", "Lift", "Logistics door" };
    private readonly double[] durations = new double[PuzzleNames.Length];
    private readonly int[] resets = new int[PuzzleNames.Length];
    private readonly int[] recoveries = new int[PuzzleNames.Length];
    private int completed;
    private double lastSplit;

    public void RecordReset(MaintenanceCheckpoint checkpoint, bool automatic)
    {
        if (completed < durations.Length && (int)checkpoint == completed)
        {
            (automatic ? recoveries : resets)[completed]++;
        }
    }

    public bool RecordCompletion(MaintenanceCheckpoint checkpoint, double elapsed)
    {
        if (completed == durations.Length || (int)checkpoint != completed + 1)
        {
            return false;
        }

        durations[completed++] = elapsed - lastSplit;
        lastSplit = elapsed;
        return completed == durations.Length;
    }

    public string FormatReport()
    {
        var report = new StringBuilder($"Maintenance playtest\nTotal {FormatTime(lastSplit)}");
        for (int i = 0; i < durations.Length; i++)
        {
            report.AppendLine();
            report.Append($"{PuzzleNames[i]}  {FormatTime(durations[i])}  |  Resets {resets[i]}  |  Falls {recoveries[i]}");
        }
        return report.ToString();
    }

    public static string FormatTime(double seconds)
    {
        var time = TimeSpan.FromSeconds(Math.Floor(seconds));
        return $"{(long)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
    }
}
