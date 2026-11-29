using System.Linq;

namespace ValheimRcon.Commands.Players
{
    internal class Whisper : PlayerRconCommand
    {
        public override string Command => "whisper";

        public override string Description => "Sends a private chat message to an online player.";

        public override string Usage => "whisper <player> <message>\n" +
            "  <player> - player name or Steam ID\n" +
            "Only this player sees the message in the chat, it is sent from the server name.\n" +
            "Example:\n" +
            "  whisper PlayerName Please move your base away from the spawn";

        protected override string OnHandle(ZNetPeer peer, ZDO zdo, CommandArgs args)
        {
            var text = string.Join(" ", args.Arguments.Skip(1)).Trim();
            if (string.IsNullOrEmpty(text))
                return "No message provided.";

            ZRoutedRpc.instance.InvokeRoutedRPC(peer.m_uid,
                "ChatMessage",
                zdo.GetPosition(),
                (int)Talker.Type.Normal,
                Plugin.CommandsUserInfo,
                text);

            return $"Sent to {peer.GetPlayerInfo()} - {text}";
        }
    }
}
