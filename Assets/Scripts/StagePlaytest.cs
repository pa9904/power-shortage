using System;
using System.Text;

[Serializable]
internal sealed class CampaignPlaytestData
{
    public PlaytestSplit[] stageTwoSplits;
    public PlaytestSplit[] stageThreeSplits;
}

[Serializable]
internal struct PlaytestSplit
{
    public bool recorded;
    public double seconds;
    public int resets;
    public int recoveries;
}

internal sealed class StagePlaytest
{
    private static readonly string[] StageTwoSections = { "Relay station", "Lift bay", "Interlock" };
    private static readonly string[] StageThreeSections = { "Service wings", "Freight hoist" };
    private double sectionStart;
    private int resets;
    private int recoveries;

    public StagePlaytest(PlaytestSplit[] saved, int sectionCount, int completedSections, double elapsed)
    {
        Splits = new PlaytestSplit[sectionCount];
        if (saved != null)
            Array.Copy(saved, Splits, Math.Min(saved.Length, completedSections));
        sectionStart = elapsed;
    }

    public PlaytestSplit[] Splits { get; }

    public void RecordReset(bool automatic)
    {
        if (automatic)
            recoveries++;
        else
            resets++;
    }

    public void CompleteSection(int section, double elapsed)
    {
        Splits[section] = new PlaytestSplit
        {
            recorded = true,
            seconds = elapsed - sectionStart,
            resets = resets,
            recoveries = recoveries
        };
        sectionStart = elapsed;
        resets = 0;
        recoveries = 0;
    }

    public static string StageTwoReport(CampaignPlaytestData data, double first, double second)
    {
        var report = BeginReport(first, second);
        AppendSplits(report, StageTwoSections, data.stageTwoSplits);
        return report.ToString();
    }

    public static string CampaignReport(CampaignPlaytestData data, double first, double second, double third)
    {
        var report = BeginReport(first, second);
        AppendSplits(report, StageTwoSections, data.stageTwoSplits);
        report.AppendLine().Append($"Stage 3 total {MaintenancePlaytest.FormatTime(third)}");
        AppendSplits(report, StageThreeSections, data.stageThreeSplits);
        return report.ToString();
    }

    private static StringBuilder BeginReport(double first, double second) =>
        new StringBuilder("Power Shortage playtest")
            .AppendLine().Append($"Stage 1 total {MaintenancePlaytest.FormatTime(first)}")
            .AppendLine().Append($"Stage 2 total {MaintenancePlaytest.FormatTime(second)}");

    private static void AppendSplits(StringBuilder report, string[] names, PlaytestSplit[] splits)
    {
        for (int i = 0; i < names.Length; i++)
        {
            report.AppendLine().Append(names[i]).Append("  ");
            var split = splits != null && i < splits.Length ? splits[i] : default;
            if (!split.recorded || !(split.seconds >= 0 && split.seconds < TimeSpan.MaxValue.TotalSeconds - 1)
                || split.resets < 0 || split.recoveries < 0)
            {
                report.Append("Unavailable");
                continue;
            }
            report.Append($"{MaintenancePlaytest.FormatTime(split.seconds)}  |  Resets {split.resets}  |  Falls {split.recoveries}");
        }
    }
}
