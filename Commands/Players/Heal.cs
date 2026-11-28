namespace ValheimRcon.Commands.Players
{
    internal class Heal : PlayerRconCommand
    {
        public override string Command => "heal";

        public override string Description => "Heals an online player.";

        public override string Usage => "heal <player> <amount>\n" +
            "  <player> - player name or Steam ID\n" +
            "  <amount> - health points to restore";

        protected override string OnHandle(ZNetPeer peer, ZDO zdo, CommandArgs args)
        {
            var value = args.GetFloat(1);
            peer.InvokeRoutedRpcToZdo("RPC_Heal", value, true);
            return $"{peer.GetPlayerInfo()} received {value.ToDisplayFormat()}hp of healing";
        }
    }
}
