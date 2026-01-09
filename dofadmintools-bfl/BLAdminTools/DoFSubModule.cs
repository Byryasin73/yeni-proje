using System.IO;
using DoFAdminTools.ChatCommands;
using DoFAdminTools.ChatCommands.AdminCommands;
using DoFAdminTools.ChatCommands.AdminCommands.Teleport;
using DoFAdminTools.ChatCommands.PublicCommands;
using DoFAdminTools.Helpers;
using DoFAdminTools.MissionBehaviors;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using Timer = System.Timers.Timer;


namespace DoFAdminTools;

public class DoFSubModule: MBSubModuleBase
{
    public static readonly string NativeModulePath =
        Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../../Modules/Native/"));

    private AutoMessageHandler _autoMessageHandler;
        
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
            
        Helper.Print("Loading...");
            
        Helper.Print("Adding Console Commands...");
        AddConsoleCommands();
            
        Helper.Print("Registering Chat Commands...");
        RegisterChatCommands();
            
        Helper.Print("Loaded.");
    }

    public override void OnMultiplayerGameStart(Game game, object starterObject)
    {
        base.OnMultiplayerGameStart(game, starterObject);
            
        Helper.Print("Adding GameHandler.");
        game.AddGameHandler<DoFGameHandler>();
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);

        if (_autoMessageHandler == null || !_autoMessageHandler.Enabled)
            _autoMessageHandler = new AutoMessageHandler();

        var options = DoFConfigOptions.Instance;
        
        if (options.CorpseFadeoutTimer >= 0)
            Mission.Current.SetMissionCorpseFadeOutTimeInSeconds(options.CorpseFadeoutTimer);
        
        if (!options.PreventHpSyncToEnemies)
            return;
        
        // Disable HP sync between enemies for all Flag Domination Gamemodes (Skirmish/Battle/Captain).
        MissionMultiplayerGameModeBase gamemode = mission.GetMissionBehavior<MissionMultiplayerGameModeBase>();
        if (gamemode is MissionMultiplayerFlagDomination && mission.GetMissionBehavior<HpSyncAntiCheat>() == null)
        {
            mission.AddMissionBehavior(new HpSyncAntiCheat());
        }

        if (gamemode is MissionMultiplayerFlagDomination mode)
        {
            _lastRemovedIndex = -1;
            gamemode.RoundController.OnRoundStarted += () => SetRemovalTimer(DoFConfigOptions.Instance.FlagRemovalTime, mode);
            gamemode.RoundController.OnRoundEnding += () =>
            {
                _currentTimer.Enabled = false;
                _currentTimer = null;
            };
        }
        
        mission.AddMissionBehavior(new FactionColorUpdater());
    }

    private Timer _currentTimer;
    private void SetRemovalTimer(int time, MissionMultiplayerFlagDomination gamemode)
    {
        if (time <= 0)
            return;

        _currentTimer = new Timer(time * 1000);
        _currentTimer.Elapsed += (_, _) => RemoveFlags(gamemode);
        _currentTimer.AutoReset = false;
        _currentTimer.Enabled = true;
    }

    private int _lastRemovedIndex = -1;
    private void RemoveFlags(MissionMultiplayerFlagDomination gamemode)
    {
        var validFlags = gamemode.AllCapturePoints.FindAll(x => x.FlagIndex != _lastRemovedIndex);
        var remainingFlag = validFlags.GetRandomElement();
        _lastRemovedIndex = remainingFlag.FlagIndex;
        
        gamemode.AllCapturePoints.ForEach(x =>
        {
            if (x.FlagIndex != _lastRemovedIndex)
            {
                gamemode.GetMethodInfo("RemoveCapturePoint").Invoke(gamemode, new []{x});
            }
        });
        
        gamemode.GetFieldValue<MultiplayerGameNotificationsComponent>("NotificationsComponent").FlagXRemaining(remainingFlag);
        GameNetwork.BeginBroadcastModuleEvent();
        GameNetwork.WriteMessage(new FlagDominationMoraleChangeMessage(gamemode.MoraleRounded));
        GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None);
        GameNetwork.BeginBroadcastModuleEvent();
        GameNetwork.WriteMessage(new FlagDominationFlagsRemovedMessage());
        GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None);
        
        gamemode.SetFieldValue("_flagRemovalOccured", true);
        gamemode.GetFieldValue<MissionMultiplayerGameModeFlagDominationClient>("_gameModeFlagDominationClient")?.OnNumberOfFlagsChanged();

        foreach (MissionBehavior missionBehavior in gamemode.Mission.MissionBehaviors)
        {
            if (missionBehavior is IFlagRemoved flagRemoved)
                flagRemoved.OnFlagsRemoved(remainingFlag.FlagIndex);
        }

        MPPerkObject.RaiseEventForAllPeers(MPPerkCondition.PerkEventFlags.FlagRemoval);
    }

    private void AddConsoleCommands() => DedicatedServerConsoleCommandManager.AddType(typeof(ConsoleCommands));
        
    private void RegisterChatCommands()
    {
        ChatCommandHandler commandHandler = ChatCommandHandler.Instance;

        commandHandler.RegisterCommand(new MeCommand());
        commandHandler.RegisterCommand(new PlayerInfoCommand());
        commandHandler.RegisterCommand(new HealCommand());
        commandHandler.RegisterCommand(new RemoveHorsesCommand());
        commandHandler.RegisterCommand(new SlayCommand());
        commandHandler.RegisterCommand(new ListSpectatorsCommand());

        // Warmup Commands
        commandHandler.RegisterCommand(new ExtendWarmupCommand());
        commandHandler.RegisterCommand(new EndWarmupCommand());

        // Teleport Commands
        commandHandler.RegisterCommand(new MoveCommand());
        commandHandler.RegisterCommand(new TeleportMeToCommand());
        commandHandler.RegisterCommand(new TeleportToMeCommand());
        commandHandler.RegisterCommand(new TeleportCommand());

        commandHandler.RegisterCommand(new SetRemovalTimerCommand());
        commandHandler.RegisterCommand(new FlagInfoCommand());
        
        
        // the help command should always be registered last, as it only shows commands registered *before* it.
        commandHandler.RegisterCommand(new HelpCommand());
    }
}