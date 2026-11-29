namespace ValheimRcon.Commands.Container
{
    internal class AddItemToContainer : ContainerRconCommand
    {
        public override string Command => "addItemToContainer";

        public override string Description => "Adds an item to a container.";

        public override string Usage => "addItemToContainer <id:userid> <item> [options]\n" +
            "  <id:userid> - container object ID (see findObjects)\n" +
            "  <item> - item prefab name, e.g. SwordIron\n" +
            "Options:\n" +
            ItemArguments.Usage +
            "  -force - modify a container owned by an online player\n" +
            "The items are added as one stack. Containers that are open (in use) are never modified.\n" +
            "Examples:\n" +
            "  addItemToContainer 12345:67890 SwordIron -quality 3 -durability 50\n" +
            "  addItemToContainer 12345:67890 SwordIron -crafter \"Old Smith\"";

        protected override string HandleInventory(CommandArgs args, ZDO zdo, Inventory inventory, string prefabName)
        {
            var itemName = args.GetString(1);
            var itemPrefab = ObjectDB.instance.GetItemPrefab(itemName);
            if (itemPrefab == null)
            {
                return $"Cannot find item prefab: {itemName}";
            }

            var itemData = itemPrefab.GetComponent<ItemDrop>().m_itemData;
            var sharedItemData = itemData.m_shared;

            var itemArguments = new ItemArguments(Plugin.ServerChatName.Value);
            var force = false;
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                if (itemArguments.TryAdd(args, index, argument))
                    continue;

                switch (argument)
                {
                    case "-force":
                        force = true;
                        break;
                    default:
                        return $"Unknown argument: {argument}";
                }
            }

            var argumentsError = itemArguments.Validate(sharedItemData, itemName);
            if (argumentsError != null)
            {
                return argumentsError;
            }

            if (!ContainerUtils.ValidateContainerModification(zdo, prefabName, force, out var validationError))
            {
                return validationError;
            }

            var clonedItem = itemData.Clone();
            clonedItem.m_dropPrefab = itemPrefab;
            clonedItem.m_stack = itemArguments.Count;
            itemArguments.Apply(clonedItem);

            if (inventory.AddItem(clonedItem))
            {
                SaveInventory(zdo, inventory);
                return $"Item {itemName} x{itemArguments.Count} added to {prefabName}";
            }

            return $"Failed to add item to {prefabName}";
        }
    }
}