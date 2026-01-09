using System.Linq;
using DoFAdminTools.Helpers;
using TaleWorlds.MountAndBlade;

namespace DoFAdminTools.ChatCommands.AdminCommands;

public class FlagInfoCommand : AdminChatCommand
{
    public override string CommandText => "flaginfo";
    public override string Description => "Shows current flags and flag removal timer setting.";
    
    public override bool CanExecute(NetworkCommunicator executor)
    {
        return base.CanExecute(executor) && 
               Mission.Current?.GetMissionBehavior<MissionMultiplayerGameModeBase>() is MissionMultiplayerFlagDomination;
    }
    
    public override bool Execute(NetworkCommunicator executor, string args)
    {
        var gamemode = Mission.Current?.GetMissionBehavior<MissionMultiplayerGameModeBase>() as MissionMultiplayerFlagDomination;
        
        if (gamemode == null)
        {
            Helper.SendMessageToPeer(executor, "This command can only be used in Flag Domination game modes.");
            return false;
        }
        
        int flagCount = gamemode.AllCapturePoints.Count;
        var flagIndices = gamemode.AllCapturePoints.Select(x => x.FlagIndex).OrderBy(x => x).ToList();
        int timerSetting = DoFConfigOptions.Instance.FlagRemovalTime;
        
        // Convert flag indices to letters (0 -> A, 1 -> B, 2 -> C, etc.)
        var flagLetters = flagIndices.Select(index => ((char)('A' + index)).ToString()).ToList();
        string flagList = string.Join(", ", flagLetters);
        Helper.SendMessageToPeer(executor, $"Current flags: {flagList} (Total: {flagCount})");
        Helper.SendMessageToPeer(executor, $"Flag removal timer setting: {timerSetting} seconds");
        
        return true;
    }
}
