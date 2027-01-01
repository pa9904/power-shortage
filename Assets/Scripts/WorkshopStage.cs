using System;
using UnityEngine;

public sealed partial class WorkshopStage : MonoBehaviour
{
    private enum Checkpoint
    {
        Workshop, Cargo, LegacyInspection, Wiring, LegacyWiring, FreightMaintenance,
        LegacyAnnex, CircuitTesting, Isolation, LegacyIsolation, LoadTesting, LegacyLoadTesting, ReturnLoop, Complete,
        Logistics, Sorting, CrossTransfer, Shipping, Linked, TransferYard, Canal, RailControl, BalanceLift, MagneticDock, CargoPress, DrainHall, FerryHall, LogisticsCore, LogisticsComplete,
        Intake, Reservoir, HeatExchange, PressureHall, TurbineHall, BranchHall, Purification, Blower, Steam, Frost, Thaw, Manifold, Cascade, CoolingDemoEnd,
        Emergency, GenerationDemoEnd,
        Transformer = 56, TransformerEnd = 57, MainBreaker = 58, MainBreakerEnd = 59, Cable = 60, CableEnd = 61, Optical = 62, OpticalEnd = 63,
        Transmission = 64, TransmissionEnd = 65, DualFeed = 66, DualFeedEnd = 67, Rotor = 68, RotorEnd = 69, Induction = 70, InductionEnd = 71, Generator = 72, Surface = 73
    }
    private const string SaveKey = "Workshop.Checkpoint";
    private const string BalanceKey = "Workshop.WestWeights";
    private const string TimeKey = "Workshop.Seconds";
    private const string MaintenanceTimeKey = "Workshop.MaintenanceSeconds";

    [SerializeField] private WorkshopPlayer player;
    [SerializeField] private WorkshopCell cell;
    [SerializeField] private Transform hand;
    [SerializeField] private WorkshopHub hub;
    [SerializeField] private GameObject cargoGate;
    [SerializeField] private GameObject inspectionEntry;
    [SerializeField] private GameObject inspectionDescent;
    [SerializeField] private GameObject inspectionShortcut;
    [SerializeField] private GameObject inspectionSignal;
    private bool returnPowered;
    private bool shortcutOpen;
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
    [SerializeField] private TransferYard yard;
    [SerializeField] private Transform yardStart;
    [SerializeField] private FreightCanal canal;
    [SerializeField] private Transform canalStart;
    [SerializeField] private RailControl rail;
    [SerializeField] private Transform railStart;
    [SerializeField] private CounterweightHall lifts;
    [SerializeField] private Transform liftStart;
    [SerializeField] private MagneticDock dock;
    [SerializeField] private Transform dockStart;
    [SerializeField] private CargoPress press;
    [SerializeField] private Transform pressStart;
    [SerializeField] private DrainHall drain;
    [SerializeField] private Transform drainStart;
    [SerializeField] private FerryHall ferry;
    [SerializeField] private Transform ferryStart;
    [SerializeField] private LogisticsCore core;
    [SerializeField] private Transform coreStart;
    [SerializeField] private CoolingStation intake, reservoir;
    [SerializeField] private Transform intakeStart, reservoirStart, coolingFinish;
    [SerializeField] private HeatExchange exchange;
    [SerializeField] private Transform exchangeStart;
    [SerializeField] private PressureHall pressure;
    [SerializeField] private Transform pressureStart;
    [SerializeField] private TurbineHall turbine;
    [SerializeField] private Transform turbineStart, branchStart;
    [SerializeField] private BranchHall branch;
    [SerializeField] private PurificationHall purification;
    [SerializeField] private Transform pureStart, blowerStart;
    [SerializeField] private BlowerHall blower;
    [SerializeField] private SteamHall steam;
    [SerializeField] private Transform steamStart, frostStart;
    [SerializeField] private FrostHall frost;
    [SerializeField] private ThawHall thaw;
    [SerializeField] private Transform thawStart, manifoldStart;
    [SerializeField] private ManifoldHall manifold;
    [SerializeField] private CascadeHall cascade;
    [SerializeField] private EmergencyHall emergency;
    [SerializeField] private Transform emergencyStart;
    [SerializeField] private TransformerHall transformer;
    [SerializeField] private Transform transformerStart;
    [SerializeField] private MainBreakerHall breaker;
    [SerializeField] private Transform breakerStart;
    [SerializeField] private StarterCableHall cable;
    [SerializeField] private Transform cableStart;
    [SerializeField] private OpticalHall optics;
    [SerializeField] private Transform opticalStart;
    [SerializeField] private TransmissionHall transmission;
    [SerializeField] private Transform transmissionStart;
    [SerializeField] private DualFeedHall dualFeed;
    [SerializeField] private Transform dualFeedStart;
    [SerializeField] private RotorHall rotor;
    [SerializeField] private Transform rotorStart;
    [SerializeField] private InductionHall induction;
    [SerializeField] private Transform inductionStart;
    [SerializeField] private GeneratorHall generator;
    [SerializeField] private Transform generatorStart;
    [SerializeField] private Transform cascadeStart;
    [SerializeField] private Transform logisticsFinish;
    [SerializeField] private SortingYard sortingYard;
    [SerializeField] private Transform sortingStart;
    [SerializeField] private GameObject sortingGate;
    [SerializeField] private CrossTransfer crossTransfer;
    [SerializeField] private GameObject crossGate;
    [SerializeField] private Transform crossStart;
    [SerializeField] private ShippingControl shipping;
    [SerializeField] private Transform shippingStart;
    [SerializeField] private GameObject shippingGate;
    [SerializeField] private LinkedBridges linked;
    [SerializeField] private Transform linkedStart;
    [SerializeField] private GameObject linkedGate;

    private Checkpoint checkpoint;
    private Transform destination;
    private Checkpoint? practiceStart;
    private bool farRoute;
    private bool delivered;
    private float flight;
    private float seconds;
    private float maintenanceSeconds, logisticsSeconds, coolingSeconds;
    private const string CoolingTimeKey = "Workshop.CoolingSeconds";
    private const string LogisticsTimeKey = "Workshop.LogisticsSeconds";
    private string feedback;

    private static int StageOf(Checkpoint point) => point >= Checkpoint.Emergency ? 4 : point >= Checkpoint.Intake ? 3 : point >= Checkpoint.Logistics ? 2 : 1;
    private int StageNumber => StageOf(checkpoint);
    private CoolingStation Cooling => checkpoint == Checkpoint.Intake ? intake : reservoir;
    internal bool IsPlaying => screen == ScreenMode.Playing;
    private bool HasCell => cell.transform.parent == hand;

    private FacilityAudio sounds;
    private RoomMachinery machinery;

    private void Start()
    {
        WorkshopPlayer.SetCursor(false);
        sounds = new FacilityAudio(gameObject);
        visuals = FacilityVisuals.Install(cell, hand);
        machinery = new RoomMachinery(sounds,transform,Camera.main.transform);
        hub.InstallMotion(sounds);
        sortingYard.InstallMotion(sounds);
    }

    private void OnDestroy() => sounds?.Dispose();

    private void LateUpdate()
    {
        if (IsPlaying || screen == ScreenMode.Paused)
            machinery.Tick(IsPlaying ? Time.deltaTime : 0,
                checkpoint == Checkpoint.Generator ? generator.MotorSound : FacilityAudio.Drive.Standard);
        if (!IsPlaying) return;
        if (checkpoint == Checkpoint.Workshop) hub.TickMotion(Time.deltaTime);
        if (checkpoint == Checkpoint.Sorting) sortingYard.TickMotion(Time.deltaTime);
        visuals?.TickAtmosphere(Time.deltaTime,
            checkpoint == Checkpoint.Sorting ? sortingYard.Moving : machinery.Moving,
            checkpoint == Checkpoint.Generator ? generator.MainSupply : 0);
    }

    private void Update()
    {
        if (!IsPlaying)
            return;
        if (Application.isFocused && Cursor.lockState == CursorLockMode.Locked)
        {
            if (OpeningDoor)
            {
                TickDoor(Time.unscaledDeltaTime);
                return;
            }
            seconds += Time.unscaledDeltaTime;
            if (checkpoint == Checkpoint.Generator) TickGenerator(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Induction) induction.Tick(Time.unscaledDeltaTime, player, sounds);
            else if (checkpoint == Checkpoint.Rotor) rotor.Tick(Time.unscaledDeltaTime, player, sounds);
            else if (checkpoint == Checkpoint.DualFeed) dualFeed.Tick(Time.unscaledDeltaTime, sounds);
            else if (checkpoint == Checkpoint.Transmission) transmission.Tick(Time.unscaledDeltaTime, player, sounds);
            else if (checkpoint == Checkpoint.Optical) optics.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Cable) cable.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.MainBreaker) breaker.Tick(Time.unscaledDeltaTime, player);
            else if (checkpoint == Checkpoint.Transformer) transformer.Tick(Time.unscaledDeltaTime, player);
            else if (checkpoint == Checkpoint.Emergency) emergency.Tick(Time.unscaledDeltaTime, player);
            else if (checkpoint == Checkpoint.Cascade) cascade.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Manifold) manifold.Tick(Time.unscaledDeltaTime, player);
            else if (checkpoint == Checkpoint.Thaw) thaw.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Frost) frost.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Steam) steam.Tick(Time.unscaledDeltaTime, player.transform.position.z);
            else if (checkpoint == Checkpoint.Blower) blower.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.Purification) purification.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.BranchHall) branch.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.TurbineHall) turbine.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.PressureHall) pressure.Tick(Time.unscaledDeltaTime);
            else if (checkpoint == Checkpoint.HeatExchange) exchange.Tick(Time.unscaledDeltaTime);
            else if (StageNumber == 3) Cooling.Tick(Time.unscaledDeltaTime, player.transform.position.z);
        }
        if (player.transform.position.y < -2 || cell.transform.position.y < -2)
        {
            ResetPuzzle();
            return;
        }
        if (wasDriving && !Driving) feedback = rail.ReturnHint;
        wasDriving = Driving;
        if (destination == null)
            return;
        flight = Mathf.MoveTowards(flight, 1f, Time.deltaTime / 1.5f);
        carrier.position = Vector3.Lerp(launch.position, destination.position, flight);
        if (flight == 1f)
        {
            delivered = destination == farReceiver;
            cell.Place(destination);
            destination = null;
            returnPowered = !delivered;
            UpdateInspection();
            feedback = delivered ? "셀이 검사대에 도착했습니다. 인도교를 건너세요." :
                shortcutOpen ? "반송대에서 셀을 회수하고 검사대 방향으로 보내세요." :
                "반송대에 전원이 들어왔습니다. 셀을 두고 인도교 중간에서 오른쪽 관제동으로 가세요.";
        }
    }

    private void TickGenerator(float dt)
    {
        if (generator.Tick(dt, player, sounds)) Save(Checkpoint.Surface);
    }

    internal void ResetPuzzle()
    {
        if (checkpoint == Checkpoint.Generator && generator.Departing && IsPlaying) return;
        machinery.Reset();
        sounds.FreightWing = StageNumber == 2;
        visuals?.ResetAtmosphere(StageNumber);
        visuals?.ResetStationFeedback();
        sounds?.StopDevices();
        wasDriving = false;
        rail.Restore(checkpoint >= Checkpoint.BalanceLift);
        lifts.Restore(checkpoint >= Checkpoint.MagneticDock);
        dock.Restore(checkpoint >= Checkpoint.CargoPress);
        press.Restore(checkpoint >= Checkpoint.DrainHall);
        drain.Restore(checkpoint >= Checkpoint.FerryHall);
        ferry.Restore(checkpoint >= Checkpoint.LogisticsCore);
        core.Restore(checkpoint >= Checkpoint.LogisticsComplete);
        intake.Restore(checkpoint >= Checkpoint.Reservoir);
        reservoir.Restore(checkpoint >= Checkpoint.HeatExchange);
        exchange.Restore(checkpoint >= Checkpoint.PressureHall);
        pressure.Restore(checkpoint >= Checkpoint.TurbineHall);
        turbine.Restore(checkpoint >= Checkpoint.BranchHall);
        branch.Restore(checkpoint >= Checkpoint.Purification);
        purification.Restore(checkpoint >= Checkpoint.Blower);
        blower.Restore(checkpoint >= Checkpoint.Steam);
        steam.Restore(checkpoint >= Checkpoint.Frost);
        frost.Restore(checkpoint >= Checkpoint.Thaw);
        thaw.Restore(checkpoint >= Checkpoint.Manifold);
        manifold.Restore(checkpoint >= Checkpoint.Cascade);
        cascade.Restore(checkpoint >= Checkpoint.CoolingDemoEnd);
        emergency.Restore(checkpoint >= Checkpoint.Transformer);
        transformer.Restore(checkpoint >= Checkpoint.TransformerEnd);
        breaker.Restore();
        cable.Restore();
        optics.Restore();
        transmission.Restore();
        dualFeed.Restore();
        rotor.Restore();
        induction.Restore();
        generator.Restore();
        destination = null;
        returnPowered = false;
        shortcutOpen = checkpoint >= Checkpoint.Wiring;
        farRoute = false;
        delivered = false;
        UpdateRouteDisplay();
        bool workshopFinished = checkpoint >= Checkpoint.Cargo;
        hub.Restore(workshopFinished);
        cargoGate.SetActive(true);
        wiringGate.SetActive(true);
        annexGate.SetActive(true);
        testingGate.SetActive(true);
        loadTestingGate.SetActive(true);
        logisticsGate.SetActive(true);
        sortingGate.SetActive(true);
        crossGate.SetActive(true);
        shippingGate.SetActive(true);
        linkedGate.SetActive(true);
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
            Checkpoint.Sorting => sortingStart,
            Checkpoint.CrossTransfer => crossStart,
            Checkpoint.Shipping => shippingStart,
            Checkpoint.Linked => linkedStart,
            Checkpoint.TransferYard => yardStart,
            Checkpoint.Canal => canalStart,
            Checkpoint.RailControl => railStart,
            Checkpoint.BalanceLift => liftStart,
            Checkpoint.MagneticDock => dockStart,
            Checkpoint.CargoPress => pressStart,
            Checkpoint.DrainHall => drainStart,
            Checkpoint.FerryHall => ferryStart,
            Checkpoint.LogisticsCore => coreStart,
            Checkpoint.LogisticsComplete => logisticsFinish,
            Checkpoint.Intake => intakeStart,
            Checkpoint.Reservoir => reservoirStart,
            Checkpoint.HeatExchange => exchangeStart,
            Checkpoint.PressureHall => pressureStart,
            Checkpoint.TurbineHall => turbineStart,
            Checkpoint.BranchHall => branchStart,
            Checkpoint.Purification => pureStart,
            Checkpoint.Blower => blowerStart,
            Checkpoint.Steam => steamStart,
            Checkpoint.Frost => frostStart,
            Checkpoint.Thaw => thawStart,
            Checkpoint.Manifold => manifoldStart,
            Checkpoint.Cascade => cascadeStart,
            Checkpoint.Emergency => emergencyStart,
            Checkpoint.Transformer => transformerStart,
            Checkpoint.MainBreaker or Checkpoint.MainBreakerEnd => breakerStart,
            Checkpoint.Cable or Checkpoint.CableEnd => cableStart,
            Checkpoint.Optical or Checkpoint.OpticalEnd => opticalStart,
            Checkpoint.Transmission or Checkpoint.TransmissionEnd => transmissionStart,
            Checkpoint.DualFeed or Checkpoint.DualFeedEnd => dualFeedStart,
            Checkpoint.Rotor or Checkpoint.RotorEnd => rotorStart,
            Checkpoint.Induction or Checkpoint.InductionEnd => inductionStart,
            Checkpoint.Generator or Checkpoint.Surface => generatorStart,
            Checkpoint.CoolingDemoEnd => coolingFinish,
            _ => workshopStart
        });
        cell.Attach(hand);
        serviceWing.Restore(cell, checkpoint >= Checkpoint.FreightMaintenance);
        freightMaintenance.Restore(checkpoint >= Checkpoint.CircuitTesting, PlayerPrefs.GetInt(BalanceKey, BalanceBay.Complete));
        maintenanceTesting.SetReference(freightMaintenance.WestMask);
        maintenanceTesting.Restore(cell, checkpoint >= Checkpoint.Isolation, checkpoint >= Checkpoint.LoadTesting);
        loadTesting.Restore(cell, checkpoint >= Checkpoint.ReturnLoop, checkpoint >= Checkpoint.Complete);
        logisticsRail.Restore(checkpoint >= Checkpoint.Sorting);
        sortingYard.Restore(checkpoint >= Checkpoint.CrossTransfer);
        crossTransfer.Restore(checkpoint >= Checkpoint.Shipping);
        shipping.Restore(checkpoint >= Checkpoint.Linked);
        linked.Restore(checkpoint >= Checkpoint.TransferYard);
        yard.Restore(checkpoint >= Checkpoint.Canal);
        canal.Restore(checkpoint >= Checkpoint.RailControl);
        feedback = checkpoint switch
        {
            Checkpoint.Cargo => "반송대로 셀을 보내 동쪽 관제동에 전원을 공급하세요.",
            Checkpoint.Wiring => "교량 릴레이를 찾으려면 점검실에 전력을 공급하세요.",
            Checkpoint.FreightMaintenance => "화물대에 셀을 싣고 따라갈 길을 찾으세요.",
            Checkpoint.CircuitTesting => "시험반을 켜고 양쪽 시험실을 확인하세요.",
            Checkpoint.Isolation => "셀을 들고 에어록에 들어가 전환 장치를 확인하세요.",
            Checkpoint.LoadTesting => "부하 시험반을 켜세요. 세 회로가 5 kW를 나눠 씁니다.",
            Checkpoint.ReturnLoop => "북쪽 소켓에 셀을 꽂고 복귀 회로를 연결하세요.",
            Checkpoint.Logistics => "적재대에 셀을 싣고 오른쪽 경사로를 올라가세요.",
            Checkpoint.Sorting => "서쪽 연결기로 상층 크레인을 켜고 동쪽 출고대까지 길을 만드세요.",
            Checkpoint.CrossTransfer => CrossTransfer.Hint,
            Checkpoint.Shipping => ShippingControl.Hint,
            Checkpoint.Linked => LinkedBridges.Hint,
            Checkpoint.TransferYard => TransferYard.Hint,
            Checkpoint.Canal => FreightCanal.Hint,
            Checkpoint.RailControl => RailControl.Hint,
            Checkpoint.BalanceLift => CounterweightHall.Hint,
            Checkpoint.MagneticDock => MagneticDock.Hint,
            Checkpoint.CargoPress => CargoPress.Hint,
            Checkpoint.DrainHall => DrainHall.Hint,
            Checkpoint.FerryHall => FerryHall.Hint,
            Checkpoint.LogisticsCore => LogisticsCore.Hint,
            Checkpoint.Intake => "팬을 끈 뒤에도 잠시 냉각이 유지됩니다.",
            Checkpoint.Reservoir => "회수조 침수 · 순환 압력 없음",
            Checkpoint.HeatExchange => HeatExchange.Hint,
            Checkpoint.PressureHall => PressureHall.Hint,
            Checkpoint.TurbineHall => TurbineHall.Hint,
            Checkpoint.BranchHall => BranchHall.Hint,
            Checkpoint.Purification => PurificationHall.Hint,
            Checkpoint.Blower => BlowerHall.Hint,
            Checkpoint.Steam => SteamHall.Hint,
            Checkpoint.Frost => FrostHall.Hint,
            Checkpoint.Thaw => ThawHall.Hint,
            Checkpoint.Manifold => ManifoldHall.Hint,
            Checkpoint.Cascade => CascadeHall.Hint,
            Checkpoint.Emergency => EmergencyHall.Hint,
            Checkpoint.Transformer => TransformerHall.Hint,
            Checkpoint.MainBreaker => MainBreakerHall.Hint,
            Checkpoint.Cable => StarterCableHall.Hint,
            Checkpoint.Optical => "전력 셀을 들고 상층 출구로 이동하세요.",
            Checkpoint.Transmission => TransmissionHall.Hint,
            Checkpoint.DualFeed => DualFeedHall.Hint,
            Checkpoint.Rotor => RotorHall.Hint,
            Checkpoint.Induction => InductionHall.Hint,
            Checkpoint.Generator => "셀을 들고 고리를 지나 하층으로 다리를 내리세요.",
            _ => "왼쪽 전력실의 파란 소켓을 바라보고 E를 눌러 셀을 꽂으세요."
        };
        Physics.SyncTransforms();
        BindRoomMotion();
    }

    private void BindRoomMotion()
    {
        switch (checkpoint)
        {
            case Checkpoint.Cargo:
                machinery.Gate(inspectionEntry, inspectionDescent, inspectionShortcut);
                machinery.Follow(carrier);
                break;
            case Checkpoint.Wiring: serviceWing.BindMotion(machinery); break;
            case Checkpoint.FreightMaintenance: freightMaintenance.BindMotion(machinery); break;
            case Checkpoint.CircuitTesting: maintenanceTesting.BindTestMotion(machinery); break;
            case Checkpoint.Isolation: maintenanceTesting.BindIsolationMotion(machinery); break;
            case Checkpoint.LoadTesting: loadTesting.BindMotion(machinery); break;
            case Checkpoint.ReturnLoop: loadTesting.BindMotion(machinery); break;
            case Checkpoint.Logistics: logisticsRail.BindMotion(machinery); break;
            case Checkpoint.CrossTransfer: crossTransfer.BindMotion(machinery); break;
            case Checkpoint.Shipping: shipping.BindMotion(machinery); break;
            case Checkpoint.Linked: linked.BindMotion(machinery); break;
            case Checkpoint.TransferYard: yard.BindMotion(machinery); break;
            case Checkpoint.Canal: canal.BindMotion(machinery); break;
            case Checkpoint.RailControl: rail.BindMotion(machinery); break;
            case Checkpoint.BalanceLift: lifts.BindMotion(machinery); break;
            case Checkpoint.MagneticDock: dock.BindMotion(machinery); break;
            case Checkpoint.CargoPress: press.BindMotion(machinery); break;
            case Checkpoint.DrainHall: drain.BindMotion(machinery); break;
            case Checkpoint.FerryHall: ferry.BindMotion(machinery); break;
            case Checkpoint.LogisticsCore: core.BindMotion(machinery); break;
            case Checkpoint.Intake: Cooling.BindMotion(machinery); break;
            case Checkpoint.Reservoir: Cooling.BindMotion(machinery); break;
            case Checkpoint.HeatExchange: exchange.BindMotion(machinery); break;
            case Checkpoint.PressureHall: pressure.BindMotion(machinery); break;
            case Checkpoint.TurbineHall: turbine.BindMotion(machinery); break;
            case Checkpoint.BranchHall: branch.BindMotion(machinery); break;
            case Checkpoint.Purification: purification.BindMotion(machinery); break;
            case Checkpoint.Blower: blower.BindMotion(machinery); break;
            case Checkpoint.Steam: steam.BindMotion(machinery); break;
            case Checkpoint.Frost: frost.BindMotion(machinery); break;
            case Checkpoint.Thaw: thaw.BindMotion(machinery); break;
            case Checkpoint.Manifold: manifold.BindMotion(machinery); break;
            case Checkpoint.Cascade: cascade.BindMotion(machinery); break;
            case Checkpoint.Emergency: emergency.BindMotion(machinery); break;
            case Checkpoint.Transformer: transformer.BindMotion(machinery); break;
            case Checkpoint.MainBreaker: breaker.BindMotion(machinery); break;
            case Checkpoint.Cable: cable.BindMotion(machinery); break;
            case Checkpoint.Optical: optics.BindMotion(machinery); break;
            case Checkpoint.Transmission: transmission.BindMotion(machinery); break;
            case Checkpoint.DualFeed: dualFeed.BindMotion(machinery); break;
            case Checkpoint.Rotor: rotor.BindMotion(machinery); break;
            case Checkpoint.Induction: induction.BindMotion(machinery); break;
            case Checkpoint.Generator: generator.BindMotion(machinery); break;
        }
    }

    internal bool Take(WorkshopCell target)
    {
        if (!IsPlaying || target != cell || cell.transform.parent != null)
            return false;
        cell.Attach(hand);
        sounds?.Collect();
        if (returnPowered)
        {
            returnPowered = false;
            UpdateInspection();
            return Report(true, shortcutOpen ? "셀을 회수했습니다. 이제 검사대로 보내세요." :
                "반송대 전원이 꺼졌습니다. 관제동을 열려면 반송대에 셀을 남겨 두세요.");
        }
        return Report(true, "셀을 집었습니다.");
    }

    internal string TargetLabel(WorkshopDevice device) =>
        checkpoint == Checkpoint.Rotor ? rotor.Prompt(device) :
        checkpoint == Checkpoint.Induction ? induction.Prompt(device) :
        checkpoint == Checkpoint.Generator ? generator.Prompt(device) :
        checkpoint == Checkpoint.DualFeed ? dualFeed.Prompt(device) :
        checkpoint == Checkpoint.Transmission ? transmission.Prompt(device) :
        checkpoint == Checkpoint.Optical ? optics.Prompt(device) :
        checkpoint == Checkpoint.Cable ? cable.Prompt(device) :
        checkpoint == Checkpoint.MainBreaker ? breaker.Prompt(device, player) :
        checkpoint == Checkpoint.Transformer ? transformer.Prompt(device) :
        checkpoint == Checkpoint.Emergency ? emergency.Prompt(device) :
        checkpoint == Checkpoint.Cascade ? cascade.Prompt(device) :
        checkpoint == Checkpoint.Manifold ? manifold.Prompt(device) :
        checkpoint == Checkpoint.Thaw && device.Command == WorkshopDevice.Action.ThawPump ? thaw.Prompt(device.Tile) :
        checkpoint == Checkpoint.Linked ? linked.Preview(device) : device.Label;

    internal bool Use(WorkshopDevice device)
    {
        if (!IsPlaying || OpeningDoor) return false;
        var before = checkpoint;
        bool held = HasCell;
        bool accepted = Use(device.Command,device.Tile);
        if (visuals && IsPlaying && checkpoint == before && before != Checkpoint.Workshop)
            visuals.Operate(device, accepted, held && !HasCell);
        return accepted;
    }

    internal bool Use(WorkshopDevice.Action action, int tile = -1)
    {
        if (!IsPlaying || OpeningDoor) return false;
        bool held = HasCell;
        var previous = checkpoint;
        bool accepted = TryUse(action, tile);
        if (visuals && previous == Checkpoint.Workshop && previous == checkpoint)
            visuals.PulseWorkshopControl(action, accepted);
        if (!accepted) sounds?.Reject();
        else if (held && !HasCell) sounds?.Insert();
        else if (!held && HasCell) sounds?.Collect();
        else if (previous != checkpoint || !IsPlaying) sounds?.OpenDoor();
        else sounds?.Switch();
        return accepted;
    }

    private bool TryUse(WorkshopDevice.Action action, int tile)
    {
        switch (action)
        {
            case WorkshopDevice.Action.HubFeed:
            case WorkshopDevice.Action.HubRoute:
            case WorkshopDevice.Action.HubReturn:
            case WorkshopDevice.Action.HubLock:
                if (checkpoint != Checkpoint.Workshop)
                    return Report(false, "정비동 점검을 마쳤습니다.");
                var (ok, hint) = hub.Use(action, cell, hand);
                return Report(ok, hint);
            case WorkshopDevice.Action.WorkshopExit:
                if (checkpoint != Checkpoint.Workshop)
                    return Report(false, "화물 검사실이 열려 있습니다.");
                if (!hub.Secured)
                    return Report(false, "서쪽 전력실과 동쪽 제어실을 거쳐 화물문을 고정하세요.");
                if (!HasCell)
                    return Report(false, "서쪽 전력실에서 셀을 회수하세요.");
                EnterZone(Checkpoint.Cargo);
                return Report(true, "화물 검사실 저장 완료. 먼저 반송대로 셀을 보내 동쪽 관제동에 전원을 공급하세요.");
            case WorkshopDevice.Action.CargoShortcut:
                if (checkpoint != Checkpoint.Cargo || shortcutOpen)
                    return Report(false, "인도교가 이미 열려 있습니다.");
                if (!returnPowered || !farRoute)
                    return Report(false, "반송대에 셀을 놓고 선로를 검사대로 전환하세요.");
                shortcutOpen = true;
                UpdateInspection();
                return Report(true, "인도교 고정 완료. 다리를 건너 반송대에서 셀을 회수한 뒤 검사대로 보내세요.");
            case WorkshopDevice.Action.Route:
                if (checkpoint != Checkpoint.Cargo)
                    return Report(false, "화물 검사를 이미 마쳤습니다.");
                if (destination != null)
                    return Report(false, "셀이 도착할 때까지 기다리세요.");
                farRoute = !farRoute;
                UpdateRouteDisplay();
                if (returnPowered && !shortcutOpen)
                    return Report(true, farRoute ? "검사대 방향입니다. 서쪽 경사로로 내려가 인도교를 고정하세요." : "반송 방향입니다. 검사실 하행문이 닫혔습니다.");
                return Report(true, farRoute ? "레일 목적지를 검사대로 바꿨습니다." : "레일 목적지를 가까운 반송대로 바꿨습니다.");
            case WorkshopDevice.Action.Send:
                if (checkpoint != Checkpoint.Cargo)
                    return Report(false, "화물 검사를 이미 마쳤습니다.");
                if (!HasCell)
                    return Report(false, "적재대로 셀을 가져오세요.");
                if (farRoute && !shortcutOpen)
                    return Report(false, "인도교가 잠겨 있습니다. 반송대로 먼저 보내 동쪽 관제동을 여세요.");
                destination = farRoute ? farReceiver : returnReceiver;
                carrier.position = launch.position;
                cell.Attach(carrier);
                delivered = false;
                flight = 0;
                return Report(true, farRoute ? "셀을 검사대로 보냅니다." : "셀을 가까운 반송대로 보냅니다.");
            case WorkshopDevice.Action.CargoExit:
                if (checkpoint != Checkpoint.Cargo)
                    return Report(false, "배선 정비실이 이미 열려 있습니다.");
                if (!delivered || !HasCell)
                    return Report(false, "셀을 검사대로 보낸 뒤 회수해서 이 단말로 가져오세요.");
                EnterZone(Checkpoint.Wiring);
                return Report(true, "검사 완료. 배선 정비실 진입 지점을 저장했습니다.");
            case WorkshopDevice.Action.WingExit:
                if (checkpoint >= Checkpoint.FreightMaintenance)
                    return Report(false, "화물 정비장이 이미 열려 있습니다.");
                if (checkpoint != Checkpoint.Wiring || !serviceWing.Cleared || !HasCell)
                    return Report(false, "교량을 고정하고 셀을 들고 건너오세요.");
                EnterZone(Checkpoint.FreightMaintenance);
                return Report(true, "화물 정비장 진입 지점을 저장했습니다.");
            case WorkshopDevice.Action.AnnexExit:
                if (checkpoint != Checkpoint.FreightMaintenance || !freightMaintenance.Cleared || !HasCell)
                    return Report(false, "화물대를 출구로 보내고 셀을 회수해 이 단말로 가져오세요.");
                EnterZone(Checkpoint.CircuitTesting);
                return Report(true, "회로 시험실 진입 지점을 저장했습니다.");
            case WorkshopDevice.Action.TestExit:
                if (checkpoint != Checkpoint.CircuitTesting || !maintenanceTesting.Tested || !HasCell)
                    return Report(false, "두 시험을 마치고 셀을 중앙 통로의 단말로 가져오세요.");
                EnterZone(Checkpoint.Isolation);
                return Report(true, "격리 반출실 진입 지점을 저장했습니다. 중앙 통로로 가세요.");
            case WorkshopDevice.Action.MaintenanceExit:
                if (checkpoint != Checkpoint.Isolation || !maintenanceTesting.BypassReleased || !HasCell)
                    return Report(false, "정비 우회로를 열고 셀을 이 단말로 가져오세요.");
                EnterZone(Checkpoint.LoadTesting);
                return Report(true, "부하 검수실 진입 지점을 저장했습니다.");
            case WorkshopDevice.Action.LoadExit:
                if (checkpoint != Checkpoint.ReturnLoop || !loadTesting.ReturnConnected || !HasCell)
                    return Report(false, "복귀 회로를 연결하고 셀을 이 단말로 가져오세요.");
                FinishWing(Checkpoint.Complete);
                return true;
            case WorkshopDevice.Action.ReturnSocket:
                if (checkpoint == Checkpoint.ReturnLoop)
                {
                    var result = loadTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint != Checkpoint.LoadTesting || !loadTesting.TransferApproved || !HasCell)
                    return Report(false, "반출 승인을 받은 뒤 서쪽 통로로 셀을 가져오세요.");
                var installed = loadTesting.Use(action, cell, hand);
                if (installed.accepted)
                    Save(Checkpoint.ReturnLoop);
                return Report(installed.accepted, installed.message);
            case WorkshopDevice.Action.LogisticsExit:
                if (checkpoint != Checkpoint.Logistics || !logisticsRail.Inspected || !HasCell)
                    return Report(false, "검사를 마친 셀을 이 단말로 가져오세요.");
                EnterZone(Checkpoint.Sorting);
                return Report(true, "화물 분류장 진입 지점을 저장했습니다. 서쪽 연결기와 상층 크레인을 확인하세요.");
            case WorkshopDevice.Action.SortExit:
                if (checkpoint != Checkpoint.Sorting || !sortingYard.Released || !HasCell)
                    return Report(false, "동쪽 출고대에서 셀을 회수해 가져오세요.");
                EnterZone(Checkpoint.CrossTransfer);
                return Report(true, CrossTransfer.Hint);
            case WorkshopDevice.Action.CrossExit:
                if (checkpoint != Checkpoint.CrossTransfer || !crossTransfer.Collected || !HasCell)
                    return Report(false, "출고대에서 셀을 회수한 뒤 단말로 가져오세요.");
                EnterZone(Checkpoint.Shipping);
                return Report(true, ShippingControl.Hint);
            case WorkshopDevice.Action.ShipExit:
                if (checkpoint != Checkpoint.Shipping || !shipping.Collected || !HasCell)
                    return Report(false, "출하 검사를 마친 셀을 회수하세요.");
                EnterZone(Checkpoint.Linked);
                return Report(true, LinkedBridges.Hint);
            case WorkshopDevice.Action.LinkExit:
                if (checkpoint != Checkpoint.Linked || !linked.Locked || !HasCell)
                    return Report(false, "B 출하선을 고정하고 셀을 회수하세요.");
                EnterZone(Checkpoint.TransferYard);
                return Report(true, TransferYard.Hint);
            case WorkshopDevice.Action.YardExit:
                if (checkpoint != Checkpoint.TransferYard || !yard.Collected || !HasCell)
                    return Report(false, "B 출하선에서 전력 셀을 회수하세요.");
                EnterZone(Checkpoint.Canal);
                return Report(true, FreightCanal.Hint);
            case WorkshopDevice.Action.CanalExit:
                if (checkpoint != Checkpoint.Canal || !canal.Collected || !HasCell)
                    return Report(false, "바지선을 고정하고 전력 셀을 회수하세요.");
                EnterZone(Checkpoint.RailControl);
                return Report(true, RailControl.Hint);
            case WorkshopDevice.Action.RailExit:
                if (checkpoint != Checkpoint.RailControl || !rail.Collected || !HasCell)
                    return Report(false, "화차에서 셀을 먼저 회수하세요.");
                EnterZone(Checkpoint.BalanceLift);
                return Report(true, CounterweightHall.Hint);
            case WorkshopDevice.Action.BalanceExit:
                if (checkpoint != Checkpoint.BalanceLift || !lifts.Delivered || !HasCell)
                    return Report(false, "B 리프트에서 전력 셀을 회수하세요.");
                EnterZone(Checkpoint.MagneticDock);
                return Report(true, MagneticDock.Hint);
            case WorkshopDevice.Action.DockExit:
                if (checkpoint != Checkpoint.MagneticDock || !dock.Recovered || !HasCell)
                    return Report(false, "셔터 안쪽에서 셀을 회수하세요.");
                EnterZone(Checkpoint.CargoPress);
                return Report(true, CargoPress.Hint);
            case WorkshopDevice.Action.PressExit:
                if (checkpoint != Checkpoint.CargoPress || !press.Clear || !HasCell)
                    return Report(false, "화물대로 셔터를 열고 셀을 회수하세요.");
                EnterZone(Checkpoint.DrainHall);
                return Report(true, DrainHall.Hint);
            case WorkshopDevice.Action.DrainExit:
                if (checkpoint != Checkpoint.DrainHall || !drain.Ready || !HasCell)
                    return Report(false, "중앙의 부표에서 셀을 회수하세요.");
                EnterZone(Checkpoint.FerryHall);
                return Report(true, FerryHall.Hint);
            case WorkshopDevice.Action.FerryExit:
                if (checkpoint != Checkpoint.FerryHall || !ferry.Delivered || !HasCell)
                    return Report(false, "화물선에서 셀을 회수하세요.");
                EnterZone(Checkpoint.LogisticsCore);
                return Report(true, LogisticsCore.Hint);
            case WorkshopDevice.Action.CoolingFan:
            case WorkshopDevice.Action.CoolingPump:
            case WorkshopDevice.Action.CoolingValve:
            {
                if (checkpoint != Checkpoint.Intake && checkpoint != Checkpoint.Reservoir) return false;
                var cooling = Cooling.Use(action, cell, hand);
                return Report(cooling.accepted, cooling.message);
            }
            case WorkshopDevice.Action.IntakeExit:
                if (checkpoint != Checkpoint.Intake || !intake.Ready || !HasCell)
                    return Report(false, "펌프에서 셀을 회수하세요.");
                EnterZone(Checkpoint.Reservoir);
                return Report(true, "회수조 침수 · 순환 압력 없음");
            case WorkshopDevice.Action.ReservoirExit:
                if (checkpoint != Checkpoint.Reservoir || !reservoir.Ready || !HasCell)
                    return Report(false, "펌프에서 셀을 회수하세요.");
                EnterZone(Checkpoint.HeatExchange);
                return Report(true, HeatExchange.Hint);
            case WorkshopDevice.Action.ExchangeExit:
                if (checkpoint != Checkpoint.HeatExchange || !exchange.Ready || !HasCell)
                    return Report(false, "출구 열교환기에서 셀을 회수하세요.");
                EnterZone(Checkpoint.PressureHall);
                return Report(true, PressureHall.Hint);
            case WorkshopDevice.Action.PressureExit:
                if (checkpoint != Checkpoint.PressureHall || !pressure.Ready || !HasCell)
                    return Report(false, "출구 대기 · 순환 안정 및 방벽 압력 필요");
                EnterZone(Checkpoint.TurbineHall);
                return Report(true, TurbineHall.Hint);
            case WorkshopDevice.Action.TurbineExit:
                if (checkpoint != Checkpoint.TurbineHall || !turbine.Ready || !HasCell)
                    return Report(false, "응축기 운전 및 셀 회수 대기");
                EnterZone(Checkpoint.BranchHall);
                return Report(true, BranchHall.Hint);
            case WorkshopDevice.Action.BranchExit:
                if (checkpoint != Checkpoint.BranchHall || !branch.Ready || !HasCell)
                    return Report(false, "출구 수조 충수 및 전력 셀 회수 대기");
                EnterZone(Checkpoint.Purification);
                return Report(true, PurificationHall.Hint);
            case WorkshopDevice.Action.PureExit:
                if (checkpoint != Checkpoint.Purification || !purification.Ready || !HasCell)
                    return Report(false, "정화수 공급 및 셀 회수 대기");
                EnterZone(Checkpoint.Blower);
                return Report(true, BlowerHall.Hint);
            case WorkshopDevice.Action.BlowerExit:
                if (checkpoint != Checkpoint.Blower || !blower.Ready || !HasCell)
                    return Report(false, "수신기에서 전력 셀을 회수하세요.");
                EnterZone(Checkpoint.Steam);
                return Report(true, SteamHall.Hint);
            case WorkshopDevice.Action.SteamExit:
                if (checkpoint != Checkpoint.Steam || !steam.Ready || !HasCell)
                    return Report(false, "반출 레일에서 셀을 회수하세요.");
                EnterZone(Checkpoint.Frost);
                return Report(true, FrostHall.Hint);
            case WorkshopDevice.Action.FrostExit:
                if (checkpoint != Checkpoint.Frost || !frost.Ready || !HasCell)
                    return Report(false, "냉각기 두 대를 가동하고 셀을 회수하세요.");
                EnterZone(Checkpoint.Thaw);
                return Report(true, ThawHall.Hint);
            case WorkshopDevice.Action.ThawPump:
                if (checkpoint != Checkpoint.Thaw) return false;
                var pumpResult = thaw.Use(tile, player, cell, hand);
                return Report(pumpResult.accepted,pumpResult.message);
            case WorkshopDevice.Action.ThawExit:
                if (checkpoint != Checkpoint.Thaw || !thaw.Ready || !HasCell)
                    return Report(false, "C 회로를 가열하고 셀을 회수하세요.");
                EnterZone(Checkpoint.Manifold);
                return Report(true, ManifoldHall.Hint);
            case WorkshopDevice.Action.ManifoldSocket:
            case WorkshopDevice.Action.ManifoldLeft:
            case WorkshopDevice.Action.ManifoldRight:
            case WorkshopDevice.Action.ManifoldValve:
                if (checkpoint != Checkpoint.Manifold) return false;
                var response = manifold.Use(action, tile, player, cell, hand);
                return Report(response.accepted, response.message);
            case WorkshopDevice.Action.ManifoldExit:
                if (checkpoint != Checkpoint.Manifold || !manifold.Ready || !HasCell)
                    return Report(false, "냉매를 순환시키고 셀을 회수하세요.");
                EnterZone(Checkpoint.Cascade);
                return Report(true, CascadeHall.Hint);
            case WorkshopDevice.Action.CascadePump:
            case WorkshopDevice.Action.CascadeValve:
            case WorkshopDevice.Action.CascadeReceive:
                if (checkpoint != Checkpoint.Cascade) return false;
                var flowResult = cascade.Use(action, tile, player, cell, hand);
                return Report(flowResult.accepted, flowResult.message);
            case WorkshopDevice.Action.EmergencyLift:
            case WorkshopDevice.Action.IntakeTwo:
            case WorkshopDevice.Action.IntakeThree:
            case WorkshopDevice.Action.ReliefValve:
            case WorkshopDevice.Action.DrainSluice:
            case WorkshopDevice.Action.EmergencySocket:
            case WorkshopDevice.Action.Starter:
            case WorkshopDevice.Action.Bypass:
            case WorkshopDevice.Action.PumpFeed:
            case WorkshopDevice.Action.LatchStarter:
            case WorkshopDevice.Action.PrimePump:
                if (checkpoint != Checkpoint.Emergency) return false;
                var power = emergency.Use(action, cell, hand, player);
                return Report(power.accepted, power.message);
            case WorkshopDevice.Action.EmergencyExit:
                if (checkpoint != Checkpoint.Emergency || !emergency.Ready || !HasCell)
                    return Report(false, "비상 전원을 복구한 뒤 셀을 회수하세요.");
                EnterZone(Checkpoint.Transformer);
                return true;
            case WorkshopDevice.Action.TransformerFeed:
            case WorkshopDevice.Action.TransformerSend:
            case WorkshopDevice.Action.TransformerRecall:
            case WorkshopDevice.Action.TransformerLift:
            case WorkshopDevice.Action.TransformerClamp:
            case WorkshopDevice.Action.TransformerRoute:
                if (checkpoint != Checkpoint.Transformer) return false;
                var transfer = transformer.Use(action, tile, cell, hand, player);
                return Report(transfer.accepted, transfer.message);
            case WorkshopDevice.Action.TransformerExit:
                if (checkpoint != Checkpoint.Transformer || !transformer.Ready || !HasCell)
                    return Report(false, "변압기 정비를 마치고 셀을 회수하세요.");
                EnterZone(Checkpoint.MainBreaker);
                return true;
            case WorkshopDevice.Action.BreakerCar:
            case WorkshopDevice.Action.BreakerWall:
                if (checkpoint != Checkpoint.MainBreaker) return false;
                var resultBreaker = breaker.Use(action, tile, cell, hand, player);
                return Report(resultBreaker.accepted, resultBreaker.message);
            case WorkshopDevice.Action.BreakerExit:
                if (checkpoint != Checkpoint.MainBreaker || !HasCell || !breaker.CanExit(player))
                    return Report(false, "회수구에서 전력 셀을 꺼내 정비문을 여세요.");
                EnterZone(Checkpoint.Cable);
                return true;
            case WorkshopDevice.Action.CableSocket:
            case WorkshopDevice.Action.CableFeed:
            case WorkshopDevice.Action.CableGuide:
                if (checkpoint != Checkpoint.Cable) return false;
                var operation = cable.Use(action, tile, cell, hand);
                return Report(operation.accepted, operation.message);
            case WorkshopDevice.Action.CableExit:
                if (checkpoint != Checkpoint.Cable || !cable.Done || !HasCell)
                    return Report(false, "발전기를 가동하고 셀을 회수하세요.");
                EnterZone(Checkpoint.Optical);
                return true;
            case WorkshopDevice.Action.OpticalSocket:
            case WorkshopDevice.Action.OpticalWinch:
                if (checkpoint != Checkpoint.Optical) return false;
                var opticalAction = optics.Use(action, tile, cell, hand);
                return Report(opticalAction.accepted, opticalAction.message);
            case WorkshopDevice.Action.OpticalExit:
                if (checkpoint != Checkpoint.Optical || !optics.Ready || !HasCell)
                    return Report(false, "출구 신호를 복구하고 셀을 회수하세요.");
                EnterZone(Checkpoint.Transmission);
                return true;
            case WorkshopDevice.Action.TransmissionPort:
            case WorkshopDevice.Action.TransmissionRoll:
            case WorkshopDevice.Action.TransmissionLift:
                if (checkpoint != Checkpoint.Transmission) return false;
                var contact = transmission.Use(action, tile, player, cell, hand);
                return Report(contact.accepted, contact.message);
            case WorkshopDevice.Action.TransmissionExit:
                if (checkpoint != Checkpoint.Transmission || !transmission.Ready || !HasCell)
                    return Report(false, "회수창에서 전력 셀을 챙기세요.");
                EnterZone(Checkpoint.DualFeed);
                return true;
            case WorkshopDevice.Action.FeedPort:
            case WorkshopDevice.Action.FeedRail:
            case WorkshopDevice.Action.FeedLever:
                if (checkpoint != Checkpoint.DualFeed) return false;
                var (okFeed, feedMessage) = dualFeed.Use(action, tile, player, cell, hand);
                return Report(okFeed, feedMessage);
            case WorkshopDevice.Action.FeedExit:
                if (checkpoint != Checkpoint.DualFeed || !dualFeed.Ready || !HasCell)
                    return Report(false, "출구 데크에서 셀을 회수하세요.");
                EnterZone(Checkpoint.Rotor);
                return true;
            case WorkshopDevice.Action.RotorTurn:
            case WorkshopDevice.Action.RotorLift:
            case WorkshopDevice.Action.RotorPort:
                if (checkpoint != Checkpoint.Rotor) return false;
                var (rotorOk, rotorMessage) = rotor.Use(action, tile, player, cell, hand);
                return Report(rotorOk, rotorMessage);
            case WorkshopDevice.Action.RotorExit:
                if (checkpoint != Checkpoint.Rotor || !rotor.Ready || !HasCell)
                    return Report(false, "회수창에서 셀을 먼저 꺼내세요.");
                EnterZone(Checkpoint.Induction);
                return true;
            case WorkshopDevice.Action.InductionSend:
            case WorkshopDevice.Action.InductionTake:
                if (checkpoint != Checkpoint.Induction || induction.Moving) return false;
                var (okInduction, inductionMessage) = induction.Use(action, cell, hand);
                return Report(okInduction, inductionMessage);
            case WorkshopDevice.Action.InductionExit:
                if (checkpoint != Checkpoint.Induction || induction.Moving || !HasCell)
                    return Report(false, "셀을 들고 출구에 연결하세요.");
                EnterZone(Checkpoint.Generator);
                return true;
            case WorkshopDevice.Action.GeneratorDock:
            case WorkshopDevice.Action.GeneratorRoute:
            case WorkshopDevice.Action.GeneratorStart:
            case WorkshopDevice.Action.GeneratorLift:
            case WorkshopDevice.Action.Surface:
                if (checkpoint != Checkpoint.Generator || generator.Moving) return false;
                var (genOk, genMessage) = generator.Use(action, tile, player, cell, hand);
                return Report(genOk, genMessage);
            case WorkshopDevice.Action.CascadeExit:
                if (checkpoint != Checkpoint.Cascade || !cascade.Ready || !HasCell)
                    return Report(false, "두 냉각기를 가동하고 16번에서 셀을 회수하세요.");
                FinishWing(Checkpoint.CoolingDemoEnd);
                return true;
            case WorkshopDevice.Action.CoreExit:
                if (checkpoint != Checkpoint.LogisticsCore || !core.Received || !HasCell)
                    return Report(false, "최종 부두 인수 대기");
                FinishWing(Checkpoint.LogisticsComplete);
                return true;
            default:
                if (checkpoint == Checkpoint.Wiring && ((action >= WorkshopDevice.Action.WingSocket && action <= WorkshopDevice.Action.WingCatch)
                    || (action >= WorkshopDevice.Action.SwingCall && action <= WorkshopDevice.Action.SwingConnect)))
                {
                    var result = serviceWing.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.FreightMaintenance && ((action >= WorkshopDevice.Action.AnnexSocket
                    && action < WorkshopDevice.Action.TestFeed)
                    || (action >= WorkshopDevice.Action.WeightOne && action <= WorkshopDevice.Action.WeightFour)))
                {
                    var result = freightMaintenance.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                bool circuitAction = (action >= WorkshopDevice.Action.TestFeed && action < WorkshopDevice.Action.IsolationSocket)
                    || (action >= WorkshopDevice.Action.Swap12 && action <= WorkshopDevice.Action.Swap34);
                bool isolationAction = (action >= WorkshopDevice.Action.IsolationSocket && action < WorkshopDevice.Action.LoadSocket)
                    || action == WorkshopDevice.Action.UnlockBypassDeck;
                if ((checkpoint == Checkpoint.CircuitTesting && circuitAction)
                    || (checkpoint == Checkpoint.Isolation && isolationAction))
                {
                    var result = maintenanceTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if ((checkpoint == Checkpoint.LoadTesting && action >= WorkshopDevice.Action.LoadSocket
                        && action < WorkshopDevice.Action.ReturnSocket)
                    || (checkpoint == Checkpoint.ReturnLoop && action == WorkshopDevice.Action.ReturnArm))
                {
                    var result = loadTesting.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Frost && action >= WorkshopDevice.Action.FrostMotor && action <= WorkshopDevice.Action.FrostSecond)
                {
                    var result = frost.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Steam && action >= WorkshopDevice.Action.SteamInlet && action <= WorkshopDevice.Action.SteamPickup)
                {
                    var result = steam.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Blower && action >= WorkshopDevice.Action.BlowerFeed && action <= WorkshopDevice.Action.BlowerReceive)
                {
                    var result = blower.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Purification && action >= WorkshopDevice.Action.PurePump && action <= WorkshopDevice.Action.PureProcess)
                {
                    var result = purification.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.BranchHall && action >= WorkshopDevice.Action.BranchPump && action <= WorkshopDevice.Action.BranchReturn)
                {
                    var result = branch.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.TurbineHall && action >= WorkshopDevice.Action.TurbineDrive && action <= WorkshopDevice.Action.TurbineCondenser)
                {
                    var result = turbine.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.PressureHall && action >= WorkshopDevice.Action.PressureCompressor && action <= WorkshopDevice.Action.PressureReturn)
                {
                    var result = pressure.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.HeatExchange && action >= WorkshopDevice.Action.ExchangeFan && action <= WorkshopDevice.Action.ExchangeBypass)
                {
                    var result = exchange.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.LogisticsCore && action >= WorkshopDevice.Action.CoreLift && action <= WorkshopDevice.Action.CoreRelay)
                {
                    var result = core.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.FerryHall && action >= WorkshopDevice.Action.FerryEngine && action <= WorkshopDevice.Action.FerryForward)
                {
                    var result = ferry.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.DrainHall && action >= WorkshopDevice.Action.DrainPump && action <= WorkshopDevice.Action.DrainReturn)
                {
                    var result = drain.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.CargoPress && action >= WorkshopDevice.Action.PressEntry && action <= WorkshopDevice.Action.PressBrake)
                {
                    var result = press.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.MagneticDock && action >= WorkshopDevice.Action.MagnetEntry && action < WorkshopDevice.Action.DockExit)
                {
                    var result = dock.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.BalanceLift && action >= WorkshopDevice.Action.BalanceLiftA && action <= WorkshopDevice.Action.BalanceExit)
                {
                    var result = lifts.Use(action, player, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.RailControl && action >= WorkshopDevice.Action.RailFeed && action <= WorkshopDevice.Action.RailExit)
                {
                    var result = rail.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Canal && action >= WorkshopDevice.Action.CanalFeed && action <= WorkshopDevice.Action.CanalExit)
                {
                    var result = canal.Use(action, tile, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.TransferYard && action >= WorkshopDevice.Action.YardFeed && action <= WorkshopDevice.Action.YardExit)
                {
                    var result = yard.Use(action, tile, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Linked && action >= WorkshopDevice.Action.LinkSocket && action < WorkshopDevice.Action.YardFeed)
                {
                    var result = linked.Use(action, cell, hand, tile);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Shipping && ((action >= WorkshopDevice.Action.ShipSocket
                    && action < WorkshopDevice.Action.LinkSocket) || ShippingHydraulics.Handles(action)))
                {
                    var result = shipping.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.CrossTransfer && ((action >= WorkshopDevice.Action.CrossWest
                    && action < WorkshopDevice.Action.ShipSocket) || ExchangeDeck.Handles(action)))
                {
                    var result = crossTransfer.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Sorting && ((action >= WorkshopDevice.Action.SortWest
                    && action < WorkshopDevice.Action.CrossWest)
                    || (action >= WorkshopDevice.Action.CraneWest && action <= WorkshopDevice.Action.CraneEast)))
                {
                    var result = sortingYard.Use(action, cell, hand);
                    return Report(result.accepted, result.message);
                }
                if (checkpoint == Checkpoint.Logistics && ((action >= WorkshopDevice.Action.LogisticsLoad
                    && action < WorkshopDevice.Action.SortWest) || action == WorkshopDevice.Action.ScanTogether
                    || action == WorkshopDevice.Action.ScanOpposite))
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
        UpdateInspection();
        returnRouteIndicator.SetActive(!farRoute);
        farRouteIndicator.SetActive(farRoute);
    }

    private void UpdateInspection()
    {
        inspectionEntry.SetActive(!returnPowered && !shortcutOpen);
        inspectionDescent.SetActive(!shortcutOpen && !(returnPowered && farRoute));
        inspectionShortcut.SetActive(!shortcutOpen);
        inspectionSignal.SetActive(farRoute || shortcutOpen);
    }

    private void EnterZone(Checkpoint next)
    {
        Save(next);
        if (IsPlaying) ResetPuzzle();
    }

    private string ZoneName => NameOf(checkpoint);
    private static string NameOf(Checkpoint point) => point switch
    {
        Checkpoint.Cargo => "화물 검사실",
        Checkpoint.Wiring => "배선 정비실",
        Checkpoint.FreightMaintenance => "화물 정비장",
        Checkpoint.CircuitTesting => "회로 시험실",
        Checkpoint.Isolation => "격리 반출실",
        Checkpoint.LoadTesting or Checkpoint.ReturnLoop or Checkpoint.Complete => "최종 부하 검수실",
        Checkpoint.Logistics => "셔틀 검사실",
        Checkpoint.Sorting => "화물 분류장",
        Checkpoint.CrossTransfer => "교차 이송실",
        Checkpoint.Shipping => "출하 제어실",
        Checkpoint.Linked => "연동 교량실",
        Checkpoint.TransferYard => "화물 재배치장",
        Checkpoint.Canal => "화물 갑문실",
        Checkpoint.RailControl => "화차 관제실",
        Checkpoint.BalanceLift => "균형 승강실",
        Checkpoint.MagneticDock => "자력 하역실",
        Checkpoint.CargoPress => "화물 압축실",
        Checkpoint.DrainHall => "물류동 배수실",
        Checkpoint.FerryHall => "화물 환승실",
        Checkpoint.LogisticsCore or Checkpoint.LogisticsComplete => "중앙 물류 통제실",
        Checkpoint.Intake => "냉각동 흡기실",
        Checkpoint.Reservoir => "냉각수 회수조",
        Checkpoint.HeatExchange => "냉각수 열교환실",
        Checkpoint.PressureHall => "냉각동 압력 조절실",
        Checkpoint.TurbineHall => "냉각동 터빈실",
        Checkpoint.BranchHall => "냉각수 분기실",
        Checkpoint.Purification => "냉각수 정화실",
        Checkpoint.Blower => "냉각탑 송풍실",
        Checkpoint.Steam => "증기 차단실",
        Checkpoint.Frost => "빙축열실",
        Checkpoint.Thaw => "해빙 제어실",
        Checkpoint.Manifold => "냉매 순환실",
        Checkpoint.Emergency => "비상 전력실",
        Checkpoint.Transformer or Checkpoint.TransformerEnd => "변압기 정비실",
        Checkpoint.MainBreaker or Checkpoint.MainBreakerEnd => "주 차단기실",
        Checkpoint.Cable or Checkpoint.CableEnd => "기동 케이블실",
        Checkpoint.Optical or Checkpoint.OpticalEnd => "발전기 광축 검사실",
        Checkpoint.Transmission or Checkpoint.TransmissionEnd => "송전 접속실",
        Checkpoint.DualFeed or Checkpoint.DualFeedEnd => "이중 송전로",
        Checkpoint.Rotor or Checkpoint.RotorEnd => "회전자 정비실",
        Checkpoint.Induction or Checkpoint.InductionEnd => "고정자 유도실",
        Checkpoint.Generator or Checkpoint.Surface => "중앙 발전기실",
        Checkpoint.Cascade or Checkpoint.CoolingDemoEnd => "냉각동 중앙 제어실",
        _ => "중앙 정비동"
    };

    private static bool IsStageEnd(Checkpoint point) =>
        point is Checkpoint.Complete or Checkpoint.LogisticsComplete or Checkpoint.CoolingDemoEnd or Checkpoint.Surface;

    private static Checkpoint SavedCheckpoint
    {
        get
        {
            int saved = PlayerPrefs.GetInt(SaveKey);
            // Reserve retired IDs so older saves never fall back to stage one.
            if (saved is 45 or 46 or 47 or 50) return Checkpoint.Emergency;
            if (saved == (int)Checkpoint.GenerationDemoEnd || saved is >= 51 and <= 55) return Checkpoint.Transformer;
            if (saved == (int)Checkpoint.TransformerEnd) return Checkpoint.MainBreaker;
            if (saved == (int)Checkpoint.MainBreakerEnd) return Checkpoint.Cable;
            if (saved == (int)Checkpoint.CableEnd) return Checkpoint.Optical;
            if (saved == (int)Checkpoint.OpticalEnd) return Checkpoint.Transmission;
            if (saved == (int)Checkpoint.TransmissionEnd) return Checkpoint.DualFeed;
            if (saved == (int)Checkpoint.DualFeedEnd) return Checkpoint.Rotor;
            if (saved == (int)Checkpoint.RotorEnd) return Checkpoint.Induction;
            if (saved == (int)Checkpoint.InductionEnd) return Checkpoint.Generator;
            if (saved < 0 || saved is 48 or 49 || saved > (int)Checkpoint.Surface) return Checkpoint.Workshop;
            return (Checkpoint)saved switch
            {
                Checkpoint.LegacyInspection => Checkpoint.Wiring,
                Checkpoint.LegacyWiring => Checkpoint.FreightMaintenance,
                Checkpoint.LegacyAnnex => Checkpoint.CircuitTesting,
                Checkpoint.LegacyIsolation => Checkpoint.LoadTesting,
                Checkpoint.LegacyLoadTesting => Checkpoint.ReturnLoop,
                var point => point
            };
        }
    }

    private void Save(Checkpoint next)
    {
        if (practiceStart.HasValue)
        {
            // ReturnLoop is a checkpoint inside the same room, not an exit.
            if (next == Checkpoint.ReturnLoop) checkpoint = next;
            else SetScreen(ScreenMode.PracticeClear);
            return;
        }
        if (next == Checkpoint.CircuitTesting)
            PlayerPrefs.SetInt(BalanceKey, freightMaintenance.WestMask);
        checkpoint = next;
        PlayerPrefs.SetInt(SaveKey, (int)checkpoint);
        PlayerPrefs.SetFloat(TimeKey, seconds);
        if (StageNumber >= 2) PlayerPrefs.SetFloat(MaintenanceTimeKey, maintenanceSeconds);
        if (StageNumber >= 3) PlayerPrefs.SetFloat(LogisticsTimeKey, logisticsSeconds);
        if (StageNumber == 4) PlayerPrefs.SetFloat(CoolingTimeKey, coolingSeconds);
        PlayerPrefs.Save();
        if (next == Checkpoint.Surface) SetScreen(ScreenMode.StageClear);
    }

    private FacilityVisuals visuals;
    private const float DoorDuration = .72f;
    private float doorRemaining;
    internal bool OpeningDoor => doorRemaining > 0;

    private void TickDoor(float dt)
    {
        doorRemaining = Mathf.Max(0, doorRemaining - dt);
        visuals.SetStageDoor(1f - doorRemaining / DoorDuration);
    }

    // Save the new spawn and the completed split together before opening the shutter.
    private void FinishWing(Checkpoint end)
    {
        if (practiceStart.HasValue)
        {
            Save(end);
            return;
        }
        Checkpoint next;
        switch (end)
        {
            case Checkpoint.Complete:
                maintenanceSeconds = seconds;
                next = Checkpoint.Logistics;
                break;
            case Checkpoint.LogisticsComplete:
                logisticsSeconds = seconds;
                next = Checkpoint.Intake;
                break;
            case Checkpoint.CoolingDemoEnd:
                coolingSeconds = seconds;
                next = Checkpoint.Emergency;
                break;
            default: throw new System.ArgumentOutOfRangeException(nameof(end));
        }
        seconds = 0;
        SetScreen(ScreenMode.Playing);
        EnterZone(next);
        if (!visuals) return;
        doorRemaining = DoorDuration;
        visuals.SetStageDoor(0);
    }

    private void Begin(bool resume)
    {
        if (!resume)
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BalanceKey);
            PlayerPrefs.DeleteKey(TimeKey);
            PlayerPrefs.DeleteKey(MaintenanceTimeKey);
            PlayerPrefs.DeleteKey(LogisticsTimeKey);
            PlayerPrefs.DeleteKey(CoolingTimeKey);
            PlayerPrefs.Save();
        }
        checkpoint = SavedCheckpoint;
        seconds = Mathf.Max(0, PlayerPrefs.GetFloat(TimeKey));
        maintenanceSeconds = Mathf.Max(0, PlayerPrefs.GetFloat(MaintenanceTimeKey));
        logisticsSeconds = Mathf.Max(0, PlayerPrefs.GetFloat(LogisticsTimeKey));
        coolingSeconds = Mathf.Max(0, PlayerPrefs.GetFloat(CoolingTimeKey));
        practiceStart = null;
        // Older builds saved the result screen between wings.
        if (IsStageEnd(checkpoint) && checkpoint != Checkpoint.Surface)
        {
            FinishWing(checkpoint);
            sounds?.OpenDoor();
            return;
        }
        if (checkpoint != Checkpoint.Surface) ResetPuzzle();
        SetScreen(IsStageEnd(checkpoint) ? ScreenMode.StageClear : ScreenMode.Playing);
    }

    internal bool Riding => checkpoint == Checkpoint.Generator && generator.Moving ||
        checkpoint == Checkpoint.Induction && induction.Moving ||
        checkpoint == Checkpoint.Rotor && rotor.Moving ||
                             checkpoint == Checkpoint.DualFeed && dualFeed.Moving ||
                             checkpoint == Checkpoint.Transmission && transmission.Moving ||
        checkpoint == Checkpoint.Optical && optics.Moving ||
        checkpoint == Checkpoint.Cable && cable.Moving ||
        checkpoint == Checkpoint.MainBreaker && breaker.Moving ||
        checkpoint == Checkpoint.Transformer && transformer.Moving ||
        checkpoint == Checkpoint.Emergency && emergency.Moving ||
        checkpoint == Checkpoint.BalanceLift && lifts.Moving ||
        checkpoint == Checkpoint.LogisticsCore && core.Riding ||
        checkpoint == Checkpoint.PressureHall && pressure.Riding ||
        checkpoint == Checkpoint.Blower && blower.Riding ||
        checkpoint == Checkpoint.Thaw && thaw.Changing ||
        checkpoint == Checkpoint.Manifold && manifold.Moving ||
        checkpoint == Checkpoint.Cascade && cascade.Busy;
    internal bool Sailing => checkpoint == Checkpoint.Frost && frost.Sailing;

    internal void SailInput()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Use(WorkshopDevice.Action.FrostMotor);
            return;
        }
        Vector2Int direction;
        if (Input.GetKeyDown(KeyCode.W)) direction = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.S)) direction = Vector2Int.down;
        else if (Input.GetKeyDown(KeyCode.A)) direction = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.D)) direction = Vector2Int.right;
        else return;
        var result = frost.Launch(direction);
        if (!result.accepted) sounds?.Reject();
        Report(result.accepted, result.message);
    }

    private bool wasDriving;
    internal bool Driving => checkpoint == Checkpoint.RailControl && rail.Driving;

    internal void DriveInput() => rail.ReadInput();

    private void OnGUI()
    {
        GUI.skin.font = WorkshopSign.KoreanFont;
        if (IsPlaying)
        {
            if (OpeningDoor || (checkpoint == Checkpoint.Generator && generator.Departing)) return;
            string mode = practiceStart.HasValue ? "연습  ·  " : "";
            if (Driving)
            {
                rail.DrawHud(mode + FormatTime(seconds));
                return;
            }

            var clock = new GUIContent($"{mode}{StageNumber}스테이지 · {ZoneName}  {FormatTime(seconds)}");
            float clockWidth = Mathf.Max(290, GUI.skin.box.CalcSize(clock).x + 16);
            float controlsWidth = Mathf.Max(120, Screen.width - clockWidth - 46);
            var controls = new GUIContent(Sailing ? "WASD 지도 방향으로 출발    E 정차 후 셀 회수    R 초기화    Esc 일시정지" : "WASD 이동    E 상호작용    R 퍼즐 초기화    Esc 일시정지");
            float height = GUI.skin.label.CalcHeight(controls, controlsWidth);
            var message = new GUIContent(feedback);
            float panelWidth = Mathf.Min(controlsWidth, Mathf.Max(GUI.skin.label.CalcSize(controls).x, GUI.skin.label.CalcSize(message).x));
            float panelHeight = 10 + Mathf.Max(28, height) + GUI.skin.label.CalcHeight(message, controlsWidth);
            Fill(new Rect(10, 10, panelWidth + 12, panelHeight), new Color(.04f, .1f, .15f, .84f));
            Fill(new Rect(10, 10, 2, panelHeight), practiceStart.HasValue ? Mint : Gold);
            GUI.Label(new Rect(16, 10, controlsWidth, height), controls);
            GUI.Label(new Rect(16, 16 + Mathf.Max(28, height), controlsWidth, 96), message);
            GUI.Box(new Rect(Screen.width - clockWidth - 16, 10, clockWidth, 30), clock);
            if (checkpoint == Checkpoint.Transmission)
                transmission.DrawHud(player.TargetDevice());
            else if (checkpoint == Checkpoint.DualFeed)
                GUI.Box(new Rect(Screen.width / 2f - 220, Screen.height - 48, 440, 32), dualFeed.Status);
            else if (checkpoint == Checkpoint.Rotor)
                rotor.DrawHud(player.TargetDevice());
            else if (checkpoint == Checkpoint.Induction)
                induction.DrawHud();
            else if (checkpoint == Checkpoint.Generator)
                generator.DrawHud();
            else if (checkpoint == Checkpoint.Optical)
                GUI.Box(new Rect(Screen.width - 316, 44, 300, 54), optics.Status);
            else if (checkpoint == Checkpoint.Cable)
                GUI.Box(new Rect(Screen.width - 316, 44, 300, 54), cable.Status);
            else if (checkpoint == Checkpoint.Transformer)
                transformer.DrawHud();
            else if (checkpoint == Checkpoint.Emergency)
                emergency.DrawHud();
            else if (checkpoint == Checkpoint.Cascade)
                cascade.DrawHud(player);
            else if (checkpoint == Checkpoint.Manifold)
                manifold.DrawHud(player);
            else if (checkpoint == Checkpoint.Thaw)
                thaw.DrawHud(player);
            else if (checkpoint == Checkpoint.Frost)
                frost.DrawHud();
            else if (checkpoint == Checkpoint.Steam)
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), steam.Status);
            else if (checkpoint == Checkpoint.Blower)
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), blower.Status);
            else if (checkpoint == Checkpoint.Purification)
            {
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), purification.Status);
                GUI.Box(new Rect(Screen.width - 306, 78, 290, 30), purification.Goal);
            }
            else if (checkpoint == Checkpoint.BranchHall)
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), branch.Status);
            else if (checkpoint == Checkpoint.PressureHall || checkpoint == Checkpoint.TurbineHall)
            {
                bool onTurbine = checkpoint == Checkpoint.TurbineHall;
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), onTurbine ? turbine.Allocation : pressure.Allocation);
                GUI.Box(new Rect(Screen.width - 306, 78, 290, 30), onTurbine ? turbine.Status : pressure.Status);
            }
            else if (StageNumber == 3)
                GUI.Box(new Rect(Screen.width - 306, 44, 290, 30), checkpoint == Checkpoint.HeatExchange ? exchange.Status : Cooling.Status);
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 11, 24, 24), "+");
                string target = Sailing ? null : player.TargetLabel();
                if (target != null)
                    GUI.Box(new Rect((Screen.width - 280) / 2f,
                        checkpoint == Checkpoint.Transmission ? Screen.height - 58 : Screen.height / 2f + 19,
                        280, 30), "E   " + target);
            }
            return;
        }

        DrawMenu();
    }

    private static string FormatTime(double elapsed)
    {
        var time = TimeSpan.FromSeconds(Math.Floor(elapsed));
        return $"{(long)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
    }
}
