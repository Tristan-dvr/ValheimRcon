namespace ValheimRcon.Commands.GlobalKeys
{
    internal class AddGlobalKeyCommand : RconCommand
    {
        public override string Command => "addGlobalKey";

        public override string Description => "Adds a global key.";

        public override string Usage => "addGlobalKey <key> [value]\n" +
            "  <key> - global key name, e.g. defeated_bonemass or playerdamage\n" +
            "  [value] - optional key value, e.g. 70 for playerdamage\n" +
            "The key is applied on the server and sent to all online players right away.\n" +
            "Setting a key that already exists replaces its value.\n" +
            "World modifier keys (playerdamage, nomap etc.) are also saved to the world settings and kept after restart.\n" +
            "Examples:\n" +
            "  addGlobalKey defeated_bonemass\n" +
            "  addGlobalKey playerdamage 70\n" +
            "  addGlobalKey nomap\n" +
            "Use worldModifiers and setWorldModifier to change world modifiers, globalKeys to see current keys.";

        protected override string OnHandle(CommandArgs args)
        {
            var key = string.Join(" ", args.Arguments).Trim();
            if (string.IsNullOrEmpty(key))
            {
                return "No key provided.";
            }

            ZoneSystem.instance.SetGlobalKey(key);
            return $"Setting global key {key}";
        }
    }
}
