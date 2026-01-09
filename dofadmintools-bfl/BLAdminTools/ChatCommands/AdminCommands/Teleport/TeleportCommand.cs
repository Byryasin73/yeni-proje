using DoFAdminTools.Helpers;
using TaleWorlds.MountAndBlade;

namespace DoFAdminTools.ChatCommands.AdminCommands.Teleport;

public class TeleportCommand: AdminChatCommand
{
    private const string SplitSequence = "@";
    public override string CommandText => "teleport";
    public override string UsageDescription => $"{base.UsageDescription} [player1] {SplitSequence} [player2]";
    public override string Description => "Teleports player2 to player1";
    public override bool Execute(NetworkCommunicator executor, string args)
    {
        var split = args.Split(SplitSequence);

        if (split.Length != 2)
        {
            Helper.SendMessageToPeer(executor, $"Could not find required parameters - provide two playernames separated by '{SplitSequence}'.");
            return false;
        }

        var name1 = split[0].Trim();
        var name2 = split[1].Trim();
        Agent agent1 = null, agent2 = null;

        foreach (NetworkCommunicator peer in GameNetwork.NetworkPeers)
        {
            if (peer.ControlledAgent is null)
                continue;

            if (peer.UserName.Contains(name1))
            {
                agent1 = peer.ControlledAgent;
                name1 = peer.UserName;
            } else if (peer.UserName.Contains(name2))
            {
                agent2 = peer.ControlledAgent;
                name2 = peer.UserName;
            }
        }
        if (agent1 is null)
        {
            Helper.SendMessageToPeer(executor, $"Could not find alive player whose name contains '{name1}'.");
            return false;
        } else if (agent2 is null)
        {
            Helper.SendMessageToPeer(executor, $"Could not find alive player whose name contains '{name2}'.");
            return false;
        }
        
        agent1.TeleportToPosition(agent2.Position);
        
        Helper.SendMessageToAllPeers($"{executor.UserName} teleported {name1} to {name2}");

        return true;
    }
}