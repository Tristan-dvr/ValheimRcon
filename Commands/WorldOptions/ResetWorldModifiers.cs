namespace ValheimRcon.Commands.WorldOptions
{
    internal class ResetWorldModifiers : RconCommand
    {
        public override string Command => "resetWorldModifiers";

        public override string Description => "Resets all world modifiers to default.";

        public override string Usage => "resetWorldModifiers\n" +
            "Removes all world modifier keys, toggles (nomap, passivemobs etc.) and the preset key.\n" +
            "Progression keys like defeated_eikthyr are not affected.";

        protected override string OnHandle(CommandArgs args)
        {
            ZoneSystem.instance.ResetWorldKeys();
            return "World modifiers reset to default";
        }
    }
}
