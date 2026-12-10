using System;
using System.IO;
using UnityEngine;

internal sealed class MaintenanceCheckpointStore
{
    internal enum ReadStatus { Missing, Ready, Recovered, Invalid, Unsupported, Unavailable }

    [Serializable]
    private sealed class SaveDocument
    {
        public int schemaVersion;
        public string zoneId;
        public string checkpointId;
        public double playSeconds;
        public double stageOneSeconds;
        public double stageTwoSeconds;
        public CampaignPlaytestData playtest;
    }

    private const int SchemaVersion = 1;
    private static readonly (MaintenanceCheckpoint Checkpoint, string ZoneId, string CheckpointId)[] CheckpointIds =
    {
        (MaintenanceCheckpoint.LiftEntrance, "maintenance", "lift_entrance"),
        (MaintenanceCheckpoint.LogisticsDoor, "maintenance", "logistics_door"),
        (MaintenanceCheckpoint.Receiving, "logistics", "receiving"),
        (MaintenanceCheckpoint.CoolingEntrance, "cooling", "entrance"),
        (MaintenanceCheckpoint.HeatExchangerEntrance, "heat_exchanger", "entrance"),
        (MaintenanceCheckpoint.CentralEntrance, "central_control", "entrance"),
        (MaintenanceCheckpoint.EmergencyExit, "emergency_exit", "entrance"),
        (MaintenanceCheckpoint.Escaped, "surface", "escaped"),
        (MaintenanceCheckpoint.StageTwoStart, "relay_station", "entrance"),
        (MaintenanceCheckpoint.StageTwoComplete, "relay_station", "complete"),
        (MaintenanceCheckpoint.StageTwoLift, "relay_station", "lift_bay"),
        (MaintenanceCheckpoint.StageTwoInterlock, "relay_station", "interlock"),
        (MaintenanceCheckpoint.StageTwoExpandedComplete, "relay_station", "extraction"),
        (MaintenanceCheckpoint.StageTwoBridge, "relay_station", "turntable"),
        (MaintenanceCheckpoint.StageTwoBridgeComplete, "relay_station", "turntable_complete"),
        (MaintenanceCheckpoint.StageThreeStart, "generator", "entrance"),
        (MaintenanceCheckpoint.StageThreeHoist, "generator", "hoist"),
        (MaintenanceCheckpoint.StageThreeComplete, "generator", "complete")
    };

    private readonly string path;
    private string BackupPath => path + ".bak";

    public MaintenanceCheckpointStore(string directory)
    {
        path = Path.Combine(directory, "checkpoint.json");
    }

    public ReadStatus Load(out MaintenanceCheckpoint checkpoint, out double playSeconds) =>
        Load(out checkpoint, out playSeconds, out _);

    public ReadStatus Load(out MaintenanceCheckpoint checkpoint, out double playSeconds, out double stageOneSeconds) =>
        Load(out checkpoint, out playSeconds, out stageOneSeconds, out _);

    public ReadStatus Load(out MaintenanceCheckpoint checkpoint, out double playSeconds, out double stageOneSeconds,
        out double stageTwoSeconds) =>
        Load(out checkpoint, out playSeconds, out stageOneSeconds, out stageTwoSeconds, out _);

    public ReadStatus Load(out MaintenanceCheckpoint checkpoint, out double playSeconds, out double stageOneSeconds,
        out double stageTwoSeconds, out CampaignPlaytestData playtest)
    {
        ReadStatus status = ReadFile(path, out checkpoint, out playSeconds, out stageOneSeconds, out stageTwoSeconds, out playtest);
        if (status != ReadStatus.Missing && status != ReadStatus.Invalid)
        {
            return status;
        }

        ReadStatus backup = ReadFile(BackupPath, out checkpoint, out playSeconds, out stageOneSeconds, out stageTwoSeconds, out playtest);
        return backup switch
        {
            ReadStatus.Ready => ReadStatus.Recovered,
            ReadStatus.Missing => status,
            _ => backup
        };
    }

    public bool TrySave(MaintenanceCheckpoint checkpoint, double playSeconds, double stageOneSeconds = 0,
        double stageTwoSeconds = 0, CampaignPlaytestData playtest = null)
    {
        var id = Array.Find(CheckpointIds, entry => entry.Checkpoint == checkpoint);
        if (id.CheckpointId == null)
        {
            return false;
        }

        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            ReadStatus previous = ReadFile(path, out _, out _, out _, out _, out _);
            if (previous == ReadStatus.Unsupported || previous == ReadStatus.Unavailable)
            {
                return false;
            }

            var document = new SaveDocument
            {
                schemaVersion = SchemaVersion,
                zoneId = id.ZoneId,
                checkpointId = id.CheckpointId,
                playSeconds = playSeconds,
                stageOneSeconds = stageOneSeconds,
                stageTwoSeconds = stageTwoSeconds,
                playtest = playtest
            };
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(document, true));
            if (previous == ReadStatus.Missing)
            {
                File.Move(temporaryPath, path);
            }
            else
            {
                // Keep the last good backup if the primary was already damaged.
                File.Replace(temporaryPath, path, previous == ReadStatus.Ready ? BackupPath : null);
            }
            return true;
        }
        catch (Exception error) when (IsFileError(error))
        {
            return false;
        }
        finally
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (Exception error) when (IsFileError(error))
            {
                // The save reader ignores temporary files.
            }
        }
    }

    public bool TryClear()
    {
        try
        {
            File.Delete(BackupPath);
            File.Delete(path);
            return true;
        }
        catch (Exception error) when (IsFileError(error))
        {
            return false;
        }
    }

    private static ReadStatus ReadFile(string file, out MaintenanceCheckpoint checkpoint, out double playSeconds,
        out double stageOneSeconds, out double stageTwoSeconds, out CampaignPlaytestData playtest)
    {
        checkpoint = MaintenanceCheckpoint.Start;
        playSeconds = 0;
        stageOneSeconds = 0;
        stageTwoSeconds = 0;
        playtest = null;
        try
        {
            var document = JsonUtility.FromJson<SaveDocument>(File.ReadAllText(file));
            if (document == null || document.schemaVersion < 1)
            {
                return ReadStatus.Invalid;
            }
            if (document.schemaVersion != SchemaVersion)
            {
                return ReadStatus.Unsupported;
            }

            checkpoint = Array.Find(CheckpointIds, entry =>
                entry.ZoneId == document.zoneId && entry.CheckpointId == document.checkpointId).Checkpoint;
            if (checkpoint == MaintenanceCheckpoint.Start)
            {
                return ReadStatus.Invalid;
            }

            // Saves written before the timer have no playSeconds field and start at zero.
            playSeconds = ReadDuration(document.playSeconds);
            stageOneSeconds = ReadDuration(document.stageOneSeconds);
            stageTwoSeconds = ReadDuration(document.stageTwoSeconds);
            playtest = document.playtest;
            return ReadStatus.Ready;
        }
        catch (Exception error) when (error is FileNotFoundException || error is DirectoryNotFoundException)
        {
            return ReadStatus.Missing;
        }
        catch (ArgumentException)
        {
            return ReadStatus.Invalid;
        }
        catch (Exception error) when (IsFileError(error))
        {
            return ReadStatus.Unavailable;
        }
    }

    private static double ReadDuration(double seconds) =>
        seconds >= 0 && seconds < TimeSpan.MaxValue.TotalSeconds - 1 ? seconds : 0;

    private static bool IsFileError(Exception error) => error is IOException || error is UnauthorizedAccessException;
}
