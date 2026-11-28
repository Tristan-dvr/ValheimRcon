namespace ValheimRcon.Commands.GlobalKeys
{
    internal class RemoveGlobalKeyCommand : RconCommand
    {
        public override string Command => "removeGlobalKey";

        public override string Description => "Removes a global key.";

        public override string Usage => "removeGlobalKey <key>\n" +
            "  <key> - global key name, the value is not needed\n" +
            "The key is removed on the server and the change is sent to all online players right away.\n" +
            "World modifier keys are also removed from the world settings.\n" +
            "Examples:\n" +
            "  removeGlobalKey defeated_bonemass\n" +
            "  removeGlobalKey playerdamage";

        protected override string OnHandle(CommandArgs args)
        {
            var key = string.Join(" ", args.Arguments).Trim();
            if (string.IsNullOrEmpty(key))
            {
                return "No key provided.";
            }

            ZoneSystem.instance.RemoveGlobalKey(key);
            return $"Removing global key {key}";
        }
    }
}
