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
    }

    private const int SchemaVersion = 1;
    private readonly string path;
    private string BackupPath => path + ".bak";

    public MaintenanceCheckpointStore(string directory)
    {
        path = Path.Combine(directory, "checkpoint.json");
    }

    public ReadStatus Load(out MaintenanceCheckpoint checkpoint)
    {
        ReadStatus status = ReadFile(path, out checkpoint);
        if (status != ReadStatus.Missing && status != ReadStatus.Invalid)
        {
            return status;
        }

        ReadStatus backup = ReadFile(BackupPath, out checkpoint);
        return backup switch
        {
            ReadStatus.Ready => ReadStatus.Recovered,
            ReadStatus.Missing => status,
            _ => backup
        };
    }

    public bool TrySave(MaintenanceCheckpoint checkpoint)
    {
        (string zoneId, string checkpointId) = checkpoint switch
        {
            MaintenanceCheckpoint.LiftEntrance => ("maintenance", "lift_entrance"),
            MaintenanceCheckpoint.LogisticsDoor => ("maintenance", "logistics_door"),
            MaintenanceCheckpoint.Receiving => ("logistics", "receiving"),
            _ => (null, null)
        };
        if (checkpointId == null)
        {
            return false;
        }

        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            ReadStatus previous = ReadFile(path, out _);
            if (previous == ReadStatus.Unsupported || previous == ReadStatus.Unavailable)
            {
                return false;
            }

            var document = new SaveDocument
            {
                schemaVersion = SchemaVersion,
                zoneId = zoneId,
                checkpointId = checkpointId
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

    private static ReadStatus ReadFile(string file, out MaintenanceCheckpoint checkpoint)
    {
        checkpoint = MaintenanceCheckpoint.Start;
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

            checkpoint = (document.zoneId, document.checkpointId) switch
            {
                ("maintenance", "lift_entrance") => MaintenanceCheckpoint.LiftEntrance,
                ("maintenance", "logistics_door") => MaintenanceCheckpoint.LogisticsDoor,
                ("logistics", "receiving") => MaintenanceCheckpoint.Receiving,
                _ => MaintenanceCheckpoint.Start
            };
            return checkpoint == MaintenanceCheckpoint.Start ? ReadStatus.Invalid : ReadStatus.Ready;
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

    private static bool IsFileError(Exception error) => error is IOException || error is UnauthorizedAccessException;
}
