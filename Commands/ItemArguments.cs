using System.Collections.Generic;

namespace ValheimRcon.Commands
{
    internal class ItemArguments
    {
        public const string Usage =
            "  -count <count> - number of items (default: 1)\n" +
            "  -quality <quality> - item quality (default: 1)\n" +
            "  -variant <variant> - item variant (default: 0)\n" +
            "  -durability <durability> - item durability (default: max for the quality)\n" +
            "  -data <key> <value> - custom item data, can be repeated\n" +
            "  -crafter <name> - crafter name shown on the item (default: server name), use quotes for names with spaces\n" +
            "  -crafter-id <id> - crafter player ID (default: -1)\n" +
            "  -nocrafter - no crafter on the item\n";

        private readonly Dictionary<string, string> _data = new Dictionary<string, string>();
        private int _quality = 1;
        private int _variant;
        private float? _durability;
        private long _crafterId = -1;
        private string _crafterName;

        public ItemArguments(string defaultCrafterName)
        {
            _crafterName = defaultCrafterName;
        }

        public int Count { get; private set; } = 1;

        public bool TryAdd(CommandArgs args, int index, string argument)
        {
            switch (argument)
            {
                case "-count":
                    Count = args.GetInt(index + 1);
                    return true;
                case "-quality":
                    _quality = args.GetInt(index + 1);
                    return true;
                case "-variant":
                    _variant = args.GetInt(index + 1);
                    return true;
                case "-durability":
                    _durability = args.GetFloat(index + 1);
                    return true;
                case "-data":
                    _data[args.GetString(index + 1)] = args.TryGetString(index + 2);
                    return true;
                case "-crafter":
                    _crafterName = args.GetString(index + 1);
                    return true;
                case "-crafter-id":
                    _crafterId = args.GetLong(index + 1);
                    return true;
                case "-nocrafter":
                    _crafterId = 0;
                    _crafterName = string.Empty;
                    return true;
                default:
                    return false;
            }
        }

        public string Validate(ItemDrop.ItemData.SharedData shared, string itemName)
        {
            if (Count < 1)
                return "Count must be at least 1";
            if (_quality < 0)
                return "Quality must be at least 0";
            if (_variant < 0)
                return "Variant must be at least 0";
            if (_variant > 0 && shared.m_variants == 0)
                return $"Item {itemName} does not have variants";
            if (_variant > 0 && _variant > shared.m_variants - 1)
                return $"Item {itemName} has only {shared.m_variants} variants";
            if (_durability < 0)
                return "Durability must be at least 0";
            return null;
        }

        public void Apply(ItemDrop.ItemData item)
        {
            item.m_quality = _quality;
            item.m_variant = _variant;
            item.m_crafterID = _crafterId;
            item.m_crafterName = _crafterName;
            item.m_customData = new Dictionary<string, string>(_data);
            if (item.m_shared.m_useDurability)
            {
                item.m_durability = _durability ?? item.GetMaxDurability();
            }
        }
    }
}
