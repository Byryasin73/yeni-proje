using DoFAdminTools.Helpers;
using TaleWorlds.MountAndBlade;

namespace DoFAdminTools.ChatCommands.AdminCommands;

public class SetRemovalTimerCommand: AdminChatCommand
{
    public override string CommandText => "setflagtimer";
    public override string Description => "Set after how many seconds the flags should spawn.";
    public override bool Execute(NetworkCommunicator executor, string args)
    {
        if (!int.TryParse(args, out int time) || time <= 0)
        {
            Helper.SendMessageToPeer(executor, "Please provide a positive number.");
            return false;
        }

        DoFConfigOptions.Instance.FlagRemovalTime = time;
        Helper.SendAdminMessageToAllPeers($"{executor.UserName} has set the flag spawn timer to {time} seconds.");
        
        return true;
    }
}