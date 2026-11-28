namespace ValheimRcon.Commands.Container
{
    internal class ClearContainerInventory : ContainerRconCommand
    {
        public override string Command => "clearContainer";

        public override string Description => "Removes all items from a container.";

        public override string Usage => "clearContainer <id:userid> [-force]\n" +
            "  <id:userid> - container object ID (see findObjects)\n" +
            "Options:\n" +
            "  -force - modify a container owned by an online player\n" +
            "Containers that are open (in use) are never modified.";

        protected override string HandleInventory(CommandArgs args, ZDO zdo, Inventory inventory, string prefabName)
        {
            var force = false;
            
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                switch (argument)
                {
                    case "-force":
                        force = true;
                        break;
                    default:
                        return $"Unknown argument {argument}";
                }
            }


            if (!ContainerUtils.ValidateContainerModification(zdo, prefabName, force, out var validationError))
            {
                return validationError;
            }

            inventory.RemoveAll();
            SaveInventory(zdo, inventory);
            return $"Cleared inventory of {prefabName}";
        }
    }
}