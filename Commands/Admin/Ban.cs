namespace ValheimRcon.Commands
{
    internal class Ban : RconCommand
    {
        public override string Command => "ban";

        public override string Description => "Bans a player from the server.";

        public override string Usage => "ban <player>\n" +
            "  <player> - player name or Steam ID";

        protected override string OnHandle(CommandArgs args)
        {
            var user = args.GetString(0);
            ZNet.instance.Ban(user);
            return $"Banned {user}";
        }
    }
}
