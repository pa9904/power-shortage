using UnityEngine;

public sealed class WorkshopDevice : MonoBehaviour
{
    public enum Action
    {
        WorkshopExit = 2, Route, Send, CargoExit,
        WingSocket, WingRoute, WingRelay, WingCatch, WingExit,
        AnnexSocket, AnnexToMiddle, AnnexTrack, AnnexWalkway, AnnexToExit, AnnexRecall, AnnexExit,
        TestFeed, TestSelect, TestWest, TestEast, TestExit,
        IsolationSocket, IsolationCycle, IsolationRelease, MaintenanceExit,
        LoadSocket, LoadAccess, LoadExhaust, LoadTransfer, LoadPurge, LoadClearance, LoadExit,
        ReturnSocket, ReturnArm,
        // Preserve serialized action IDs after removing the old verification button.
        LogisticsLoad = ReturnArm + 2, LogisticsSend, LogisticsRecall, LogisticsInspect, LogisticsReceive, LogisticsExit,
        SortWest, SortEast, SortRecall, SortLink, SortRelease, SortExit,
        CrossWest, CrossEast, CrossSwapWest, CrossSwapEast, CrossCheckWest, CrossCheckEast,
        CrossDispatch, CrossCollect, CrossExit,
        ShipSocket, ShipBridge, ShipLockPower, ShipRail, ShipLock, ShipSend, ShipRecall,
        ShipInspect, ShipForward, ShipCollect, ShipExit,
        LinkSocket, Link12, Link23, Link13, LinkAuthorize, LinkLock, LinkExit,
        HubFeed, HubRoute, HubReturn, HubLock, CargoShortcut, SwingCall, SwingTurn, SwingConnect,
        WeightOne, WeightTwo, WeightThree, WeightFour, Swap12, Swap23, Swap34, UnlockBypassDeck, ScanTogether, ScanOpposite,
        CraneWest, CraneBuffer, CraneEast,
        DeckBlueStep, DeckBlueJump, DeckUndo, DeckGoldJump, DeckGoldStep,
        TankA, TankB, TankC, TankReset,
        CircuitUndo, CircuitReset, CircuitTile,
        YardFeed, YardSlide, YardUndo, YardReset, YardApprove, YardRelease, YardCollect, YardExit,
        CanalFeed, PumpAB, PumpBC, PumpCD, PumpDA, CanalUndo, CanalReset, CanalOpen, CanalCollect, CanalExit,
        RailFeed, RailFirst, RailSecond, RailCollect, RailExit,
        BalanceLiftA, BalanceBrake, BalanceShutter, BalanceBypass, BalanceLiftB, BalanceExit,
        MagnetEntry, MagnetService, MagnetExit, MagnetSend, MagnetReceive, HatchFeed, HatchTake, DockExit,
        PressEntry, PressMiddle, PressEnd, PressAdvance, PressBrake, PressExit,
        DrainPump, DrainPinA, DrainPinB, DrainFloat, DrainReturn, DrainExit,
        FerryEngine, FerryEntryBridge, FerryWinch, FerryCatch, FerrySend, FerryForward, FerryExit,
        CoreLift, CoreBrake, CorePump, CorePin, CoreValve, CoreEngine, CoreLaunch, CoreRelay, CoreExit,
        CoolingFan, CoolingPump, CoolingValve, IntakeExit, ReservoirExit,
        ExchangeFan, ExchangeDrive, ExchangeInlet, ExchangeOutlet, ExchangeSend, ExchangeRecall, ExchangeBypass, ExchangeExit,
        PressureCompressor, PressureLift, PressureWall, PressurePipe, PressureFan, PressureCooler, PressureReturn, PressureExit,
        TurbineDrive, TurbineBrake, TurbineFeed, TurbineReturn, TurbineFan, TurbineCondenser, TurbineExit,
        BranchPump, BranchValve, BranchPinFilter, BranchPinReturn, BranchFilter, BranchReturn, BranchExit,
        PurePump, PureFill, PureFilter, PureDrain, PureRoute, PureProcess, PureExit,
        BlowerFeed, BlowerFirst, BlowerSecond, BlowerDuct, BlowerLink, BlowerSend, BlowerReceive, BlowerExit,
        SteamInlet, SteamBridge, SteamExhaust, SteamSelect, SteamSend, SteamPickup, SteamExit,
        FrostMotor, FrostFirst, FrostSecond, FrostExit,
        ThawPump, ThawExit,
        ManifoldSocket, ManifoldLeft, ManifoldRight, ManifoldValve, ManifoldExit,
        CascadePump, CascadeValve, CascadeReceive, CascadeExit,
        EmergencySocket, Starter, Bypass, PumpFeed, LatchStarter, PrimePump, EmergencyExit,
        EmergencyLift, IntakeTwo, IntakeThree, ReliefValve, DrainSluice,
        TransformerFeed, TransformerSend, TransformerRecall, TransformerLift, TransformerClamp, TransformerRoute, TransformerExit,
        BreakerCar, BreakerWall, BreakerExit,
        CableSocket, CableFeed, CableGuide, CableExit,
        OpticalSocket, OpticalWinch, OpticalExit,
        TransmissionPort, TransmissionRoll, TransmissionLift, TransmissionExit,
        FeedPort, FeedRail, FeedLever, FeedExit,
        RotorPort, RotorTurn, RotorLift, RotorExit,
        InductionSend, InductionTake, InductionExit,
        GeneratorDock, GeneratorRoute, GeneratorStart, GeneratorLift, Surface
    }

    [SerializeField] private Action action;
    [SerializeField] private string label;

    [SerializeField] private int tile;
    internal int Tile => tile;
    internal Action Command => action;
    internal string Label => label;
}
