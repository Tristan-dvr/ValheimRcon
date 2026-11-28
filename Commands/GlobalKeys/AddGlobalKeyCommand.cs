namespace ValheimRcon.Commands.GlobalKeys
{
    internal class AddGlobalKeyCommand : RconCommand
    {
        public override string Command => "addGlobalKey";

        public override string Description => "Adds a global key.";

        public override string Usage => "addGlobalKey <key>\n" +
            "Example:\n" +
            "  addGlobalKey defeated_bonemass";

        protected override string OnHandle(CommandArgs args)
        {
            var key = args.GetString(0);

            ZoneSystem.instance.GlobalKeyAdd(key, true);
            return $"Added global key: {key}";
        }
    }
}
