namespace ValheimRcon.Commands
{
    internal class SayPing : RconCommand
    {
        public override string Command => "ping";

        public override string Description => "Pings a map position for all players.";

        public override string Usage => "ping <x> <y> <z>";

        protected override string OnHandle(CommandArgs args)
        {
            var position = args.GetVector3(0);

            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody,
                "ChatMessage",
                position,
                (int)Talker.Type.Ping,
                Plugin.CommandsUserInfo,
                "");

            return $"Ping sent to {position.ToDisplayFormat()}";
        }
    }
}
