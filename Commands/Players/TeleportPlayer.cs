namespace ValheimRcon.Commands.Players
{
    internal class TeleportPlayer : PlayerRconCommand
    {
        public override string Command => "teleport";

        public override string Description => "Teleports an online player to a position.";

        public override string Usage => "teleport <player> <x> <y> <z>\n" +
            "  <player> - player name or Steam ID";

        protected override string OnHandle(ZNetPeer peer, ZDO zdo, CommandArgs args)
        {
            var position = args.GetVector3(1);

            peer.InvokeRoutedRpcToZdo("RPC_TeleportTo", position, zdo.GetRotation(), true);
            return $"Player {peer.GetPlayerInfo()} teleported to {position.ToDisplayFormat()}";
        }
    }
}
