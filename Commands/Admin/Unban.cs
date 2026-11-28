namespace ValheimRcon.Commands
{
    internal class Unban : RconCommand
    {
        public override string Command => "unban";

        public override string Description => "Unbans a player.";

        public override string Usage => "unban <player>\n" +
            "  <player> - player name or Steam ID";

        protected override string OnHandle(CommandArgs args)
        {
            var user = args.GetString(0);
            ZNet.instance.Unban(user);
            return $"{user} unbanned";
        }
    }
}
