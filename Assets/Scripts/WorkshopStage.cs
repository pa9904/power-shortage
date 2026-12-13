using System;
using UnityEngine;

public sealed class WorkshopStage : MonoBehaviour
{
    private enum Checkpoint
    {
        Workshop, Cargo, LegacyInspection, Wiring, LegacyWiring, FreightMaintenance,
        LegacyAnnex, CircuitTesting, Isolation, LegacyIsolation, LoadTesting, LegacyLoadTesting, ReturnLoop, Complete,
        Logistics, LogisticsComplete
    }
    private const string SaveKey = "Workshop.Checkpoint";
    private const string TimeKey = "Workshop.Seconds";
    private const string MaintenanceTimeKey = "Workshop.MaintenanceSeconds";

    [SerializeField] private WorkshopPlayer player;
    [SerializeField] private WorkshopCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private Transform pedestal;
    [SerializeField] private Transform socket;
    [SerializeField] private GameObject shutter;
    [SerializeField] private GameObject serviceGate;
    [SerializeField] private GameObject cargoGate;
    [SerializeField] private Transform launch;
    [SerializeField] private Transform carrier;
    [SerializeField] private Transform returnReceiver;
    [SerializeField] private Transform farReceiver;
    [SerializeField] private GameObject returnRouteIndicator;
    [SerializeField] private GameObject farRouteIndicator;
    [SerializeField] private Transform workshopStart;
    [SerializeField] private Transform cargoStart;
    [SerializeField] private ServiceWing serviceWing;
    [SerializeField] private GameObject wiringGate;
    [SerializeField] private Transform wiringStart;
    [SerializeField] private FreightMaintenance freightMaintenance;
    [SerializeField] private GameObject annexGate;
    [SerializeField] private Transform annexStart;
    [SerializeField] private MaintenanceTesting maintenanceTesting;
    [SerializeField] private GameObject testingGate;
    [SerializeField] private Transform testingStart;
    [SerializeField] private Transform isolationStart;
    [SerializeField] private LoadTesting loadTesting;
    [SerializeField] private GameObject loadTestingGate;
    [SerializeField] private Transform loadTestingStart;
    [SerializeField] private Transform returnLoopStart;
    [SerializeField] private Transform finish;
    [SerializeField] private LogisticsRail logisticsRail;
    [SerializeField] private GameObject logisticsGate;
    [SerializeField] private Transform logisticsStart;
    [SerializeField] private Transform logisticsFinish;

    private Checkpoint checkpoint;
    private Transform destination;
    private bool atTitle = true;
    private bool confirmRestart;
    private bool farRoute;
    private bool delivered;
    private float flight;
    private float seconds;
    private float maintenanceSeconds;
    private string feedback;

    private bool InLogistics => checkpoint >= Checkpoint.Logistics;
    internal bool IsPlaying => !atTitle && checkpoint != Checkpoint.Complete && checkpoint != Checkpoint.LogisticsComplete;
    private bool HasCell => cell.transform.parent == hand;

    private void Start() => WorkshopPlayer.SetCursor(false);

    private void Update()
    {
        if (!IsPlaying)
            return;
        if (Application.isFocused && Cursor.lockState == CursorLockMode.Locked)
            seconds += Time.unscaledDeltaTime;
        if (player.transform.position.y < -2 || cell.transform.position.y < -2)
        {
            ResetPuzzle();
            return;
        }
        if (destination == null)
            return;
        flight = Mathf.MoveTowards(flight, 1f, Time.deltaTime / 1.5f);
        carrier.position = Vector3.Lerp(launch.position, destination.position, flight);
        if (flight == 1f)
        {
            delivered = destination == farReceiver;
            cell.Place(destination);
            destination = null;
            feedback = delivered ? "Cell reached inspection. Cross the service catwalk." : "Cell returned to the near receiver.";
        }
    }

    internal void ResetPuzzle()
    {
        destination = null;
        farRoute = false;
        delivered = false;
        UpdateRouteDisplay();
        shutter.SetActive(true);
        bool workshopFinished = checkpoint >= Checkpoint.Cargo;
        serviceGate.SetActive(!workshopFinished);
        cargoGate.SetActive(!workshopFinished);
        wiringGate.SetActive(checkpoint < Checkpoint.Wiring);
        annexGate.SetActive(checkpoint < Checkpoint.FreightMaintenance);
        testingGate.SetActive(checkpoint < Checkpoint.CircuitTesting);
        loadTestingGate.SetActive(checkpoint < Checkpoint.LoadTesting);
        logisticsGate.SetActive(!InLogistics);
        player.MoveTo(checkpoint switch
        {
            Checkpoint.Cargo => cargoStart,
            Checkpoint.Wiring => wiringStart,
            Checkpoint.FreightMaintenance => annexStart,
            Checkpoint.CircuitTesting => testingStart,
            Checkpoint.Isolation => isolationStart,
            Checkpoint.LoadTesting => loadTestingStart,
            Checkpoint.ReturnLoop => returnLoopStart,
            Checkpoint.Complete => finish,
            Checkpoint.Logistics => logisticsStart,
            Checkpoint.LogisticsComplete => logisticsFinish,
            _ => workshopStart
        });
        if (workshopFinished)
            cell.Attach(hand);
        else
            cell.Place(pedestal);
        serviceWing.Restore(cell, checkpoint >= Checkpoint.FreightMaintenance);
        freightMaintenance.Restore(checkpoint >= Checkpoint.CircuitTesting);
        maintenanceTesting.Restore(cell, checkpoint >= Checkpoint.Isolation, checkpoint >= Checkpoint.LoadTesting);
        loadTesting.Restore(cell, checkpoint >= Checkpoint.ReturnLoop, checkpoint >= Checkpoint.Complete);
        logisticsRail.Restore(checkpoint == Checkpoint.LogisticsComplete);
        feedback = checkpoint switch
        {
            Checkpoint.Cargo => "Select the rail destination and send the cell to inspection.",
            Checkpoint.Wiring => "Power the service room to reach the bridge relay.",
            Checkpoint.FreightMaintenance => "Load the cell on the freight deck. Find a way for personnel to follow it.",
            Checkpoint.CircuitTesting => "Power the test board. Look for the two inspection bays.",
            Checkpoint.Isolation => "Take the cell into the airlock and inspect the interlock controls.",
            Checkpoint.LoadTesting => "Power the load board. The three circuits share a 5 kW supply.",
            Checkpoint.ReturnLoop => "Install the cell in the north socket to test the return circuit.",
            Checkpoint.Logistics => "Load the cell. Check the inspection station before collecting it at delivery.",
            _ => "Take the cell from its stand."
        };
        Physics.SyncTransforms();
    }

    internal bool Take(WorkshopCell target)
    {
        if (!IsPlaying || target != cell || cell.transform.parent != null)
            return false;
        cell.Attach(hand);
        return Report(true, "Cell in hand.");
    }

    internal bool Use(WorkshopDevice.Action action)
    {
        if (!IsPlaying)
            return false;
        switch (action)
        {
            case WorkshopDevice.Action.Power:
                if (cell.transform.parent == socket)
                {
                    cell.Attach(hand);
                    shutter.SetActive(true);
                    return Report(true, "Cell recovered. The service gate can stay open.");
                }
                if (!HasCell)
                    return Report(false, "Bring the cell to this socket.");
                cell.Attach(socket);
                shutter.SetActive(false);
                return Report(true, "Shutter powered. Find the manual release beyond it.");
            case WorkshopDevice.Action.Release:
                serviceGate.SetActive(false);
                return Report(true, "Service gate released.");
            case WorkshopDevice.Action.WorkshopExit:
                if (checkpoint != Checkpoint.Workshop)
                    return Report(false, "The freight hall is open.");
                if (serviceGate.activeSelf || !HasCell)
                    return Report(false, "Release the service gate and bring the cell.");
                cargoGate.SetActive(false);
                Save(Checkpoint.Cargo);
                return Report(true, "Freight hall checkpoint saved.");
            case WorkshopDevice.Action.Route:
                if (checkpoint != Checkpoint.Cargo)
                    return Report(false, "The freight inspection is complete.");
                if (destination != null)
                    return Report(false, "Wait for the cell to reach its destination.");
                farRoute = !farRoute;
                UpdateRouteDisplay();
                return Report(true, farRoute ? "Route set to inspection." : "Route set to the near receiver.");
            case WorkshopDevice.Action.Send:
                if (checkpoint != Checkpoint.Cargo)
                    return Report(false, "The freight inspection is complete.");
                if (!HasCell)
                    return Report(false, "Carry the cell to the loading tray.");
                destination = farRoute ? farReceiver : returnReceiver;
                carrier.position = launch.position;
                cell.Attach(carrier);
                delivered = false;
                flight = 0;
                return Report(true, farRoute ? "Sending the cell to inspection." : "Sending the cell back to the near receiver.");
            case WorkshopDevice.Action.CargoExit:
                if (checkpoint >= Checkpoint.Wiring)
                    return Report(false, "The wiring wing is already open.");
                if (!delivered || !HasCell)
                    return Report(false, "Send the cell to inspection and bring it to this terminal.");
                wiringGate.SetActive(false);
                Save(Checkpoint.Wiring);
                return Report(true, "Inspection complete. Wiring wing checkpoint saved.");
            case WorkshopDevice.Action.WingExit:
                if (checkpoint >= Checkpoint.FreightMaintenance)
                    return Report(false, "The freight maintenance annex is already open.");
                if (checkpoint != Checkpoint.Wiring || !serviceWing.Cleared || !HasCell)
                    return Report(false, "Lock the bridge and bring the cell across.");
                annexGate.SetActive(false);
                Save(Checkpoint.FreightMaintenance);
                return Report(true, "Freight maintenance checkpoint saved.");
            case WorkshopDevice.Action.AnnexExit:
                if (checkpoint != Checkpoint.FreightMaintenance || !freightMaintenance.Cleared || !HasCell)
                    return Report(false, "Deliver the freight deck and bring the cell to this terminal.");
                testingGate.SetActive(false);
                Save(Checkpoint.CircuitTesting);
                return Report(true, "Circuit testing checkpoint saved.");
            case WorkshopDevice.Action.TestExit:
                if (checkpoint != Checkpoint.CircuitTesting || !maintenanceTesting.Tested || !HasCell)
                    return Report(false, "Log both inspections and bring the cell to the clearance desk.");
                Save(Checkpoint.Isolation);
                return Report(true, "Isolation checkpoint saved. Take the central corridor.");
            case WorkshopDevice.Action.MaintenanceExit:
                if (checkpoint != Checkpoint.Isolation || !maintenanceTesting.BypassReleased || !HasCell)
                    return Report(false, "Release the service bypass and bring the cell to this terminal.");
                loadTestingGate.SetActive(false);
                Save(Checkpoint.LoadTesting);
                return Report(true, "Load testing checkpoint saved.");
            case WorkshopDevice.Action.LoadExit:
                if (checkpoint != Checkpoint.ReturnLoop || !loadTesting.ReturnVerified || !HasCell)
                    return Report(false, "Verify the return circuit and bring the cell to this terminal.");
                Save(Checkpoint.Complete);
                WorkshopPlayer.SetCursor(false);
                return true;
            case WorkshopDevice.Action.ReturnSocket:
                if (checkpoint == Checkpoint.ReturnLoop)
                {
                    var result = loadTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint != Checkpoint.LoadTesting || !loadTesting.TransferApproved || !HasCell)
                    return Report(false, "Get transfer clearance and carry the cell here through the west passage.");
                var installed = loadTesting.Use(action, cell, hand);
                if (installed.accepted)
                    Save(Checkpoint.ReturnLoop);
                return Report(installed.accepted, installed.message);
            case WorkshopDevice.Action.LogisticsExit:
                if (checkpoint != Checkpoint.Logistics || !logisticsRail.Inspected || !HasCell)
                    return Report(false, "Bring the inspected cell to this terminal.");
                Save(Checkpoint.LogisticsComplete);
                WorkshopPlayer.SetCursor(false);
                return true;
            default:
                if (checkpoint == Checkpoint.Wiring && action < WorkshopDevice.Action.AnnexSocket)
                {
                    var result = serviceWing.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.FreightMaintenance && action >= WorkshopDevice.Action.AnnexSocket
                    && action < WorkshopDevice.Action.TestFeed)
                {
                    var result = freightMaintenance.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if ((checkpoint == Checkpoint.CircuitTesting && action >= WorkshopDevice.Action.TestFeed
                        && action < WorkshopDevice.Action.IsolationSocket)
                    || (checkpoint == Checkpoint.Isolation && action >= WorkshopDevice.Action.IsolationSocket
                        && action < WorkshopDevice.Action.LoadSocket))
                {
                    var result = maintenanceTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if ((checkpoint == Checkpoint.LoadTesting && action >= WorkshopDevice.Action.LoadSocket
                        && action < WorkshopDevice.Action.ReturnSocket)
                    || (checkpoint == Checkpoint.ReturnLoop && action >= WorkshopDevice.Action.ReturnArm
                        && action < WorkshopDevice.Action.LogisticsLoad))
                {
                    var result = loadTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Logistics && action >= WorkshopDevice.Action.LogisticsLoad)
                {
                    var result = logisticsRail.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                return false;
        }
    }

    private bool Report(bool accepted, string message)
    {
        feedback = message;
        return accepted;
    }

    private void UpdateRouteDisplay()
    {
        returnRouteIndicator.SetActive(!farRoute);
        farRouteIndicator.SetActive(farRoute);
    }

    private void Save(Checkpoint next)
    {
        checkpoint = next;
        PlayerPrefs.SetInt(SaveKey, (int)checkpoint);
        PlayerPrefs.SetFloat(TimeKey, seconds);
        if (InLogistics)
            PlayerPrefs.SetFloat(MaintenanceTimeKey, maintenanceSeconds);
        PlayerPrefs.Save();
    }

    private void BeginLogistics()
    {
        if (checkpoint != Checkpoint.Complete)
            return;
        maintenanceSeconds = seconds;
        seconds = 0;
        Save(Checkpoint.Logistics);
        ResetPuzzle();
        WorkshopPlayer.SetCursor(true);
    }

    private void Begin(bool resume)
    {
        if (!resume)
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(TimeKey);
            PlayerPrefs.DeleteKey(MaintenanceTimeKey);
            PlayerPrefs.Save();
        }
        checkpoint = (Checkpoint)Mathf.Clamp(PlayerPrefs.GetInt(SaveKey), 0, (int)Checkpoint.LogisticsComplete);
        if (checkpoint == Checkpoint.LegacyInspection)
            checkpoint = Checkpoint.Wiring;
        if (checkpoint == Checkpoint.LegacyWiring)
            checkpoint = Checkpoint.FreightMaintenance;
        if (checkpoint == Checkpoint.LegacyAnnex)
            checkpoint = Checkpoint.CircuitTesting;
        if (checkpoint == Checkpoint.LegacyIsolation)
            checkpoint = Checkpoint.LoadTesting;
        if (checkpoint == Checkpoint.LegacyLoadTesting)
            checkpoint = Checkpoint.ReturnLoop;
        seconds = Mathf.Max(0, PlayerPrefs.GetFloat(TimeKey));
        maintenanceSeconds = Mathf.Max(0, PlayerPrefs.GetFloat(MaintenanceTimeKey));
        atTitle = false;
        confirmRestart = false;
        ResetPuzzle();
        WorkshopPlayer.SetCursor(IsPlaying);
    }

    private void OnGUI()
    {
        if (IsPlaying)
        {
            GUI.Label(new Rect(16, 10, 515, 24), "WASD Move   E Interact   R Reset puzzle   Esc Release cursor");
            GUI.Label(new Rect(16, 35, Screen.width - 32, 25), feedback);
            GUI.Box(new Rect(Screen.width - 168, 10, 152, 28), $"Stage {(InLogistics ? 2 : 1)}  {FormatTime(seconds)}");
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 11, 24, 24), "+");
                string target = player.TargetLabel();
                if (target != null)
                    GUI.Box(new Rect((Screen.width - 220) / 2f, Screen.height / 2f + 19, 220, 27), "E   " + target);
            }
            return;
        }

        const float width = 370;
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - 180) / 2, width, 180), GUI.skin.box);
        if (atTitle)
        {
            GUILayout.Label("POWER SHORTAGE");
            if (confirmRestart)
            {
                GUILayout.Label("Start over from the workshop?");
                if (GUILayout.Button("Start over", GUILayout.Height(32)))
                    Begin(false);
                if (GUILayout.Button("Back", GUILayout.Height(32)))
                    confirmRestart = false;
            }
            else
            {
                GUI.enabled = PlayerPrefs.HasKey(SaveKey);
                if (GUILayout.Button("Continue", GUILayout.Height(32)))
                    Begin(true);
                GUI.enabled = true;
                if (GUILayout.Button("New Game", GUILayout.Height(32)))
                {
                    if (PlayerPrefs.HasKey(SaveKey))
                        confirmRestart = true;
                    else
                        Begin(false);
                }
            }
        }
        else
        {
            GUILayout.Label(InLogistics ? "LOGISTICS INTRO COMPLETE" : "MAINTENANCE WING COMPLETE");
            if (InLogistics)
                GUILayout.Label($"Stage 1  {FormatTime(maintenanceSeconds)}");
            GUILayout.Label($"Stage {(InLogistics ? 2 : 1)}  {FormatTime(seconds)}");
            if (!InLogistics && GUILayout.Button("Start Stage 2 - Logistics", GUILayout.Height(32)))
                BeginLogistics();
            if (GUILayout.Button("Return to title", GUILayout.Height(32)))
                atTitle = true;
        }
        GUILayout.EndArea();
    }

    private static string FormatTime(float elapsed) => TimeSpan.FromSeconds(Math.Floor(elapsed)).ToString(@"hh\:mm\:ss");
}
