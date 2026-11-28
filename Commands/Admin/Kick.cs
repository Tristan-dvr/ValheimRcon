using System.Collections.Generic;

namespace ValheimRcon.Commands
{
    internal class Kick : RconCommand
    {
        public override string Command => "kick";

        public override string Description => "Kicks a player from the server.";

        public override string Usage => "kick <player>\n" +
            "  <player> - player name or Steam ID";

        protected override string OnHandle(CommandArgs args)
        {
            var user = args.GetString(0);
            ZNet.instance.Kick(user);
            return $"Kicked {user}";
        }
    }
}
