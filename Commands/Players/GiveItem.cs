using System;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;
using ValheimRcon.ZDOInfo;
using Object = UnityEngine.Object;

namespace ValheimRcon.Commands.Players
{
    internal class GiveItem : PlayerRconCommand
    {
        public override string Command => "give";

        public override string Description => "Drops an item at an online player's position.";

        public override string Usage => "give <player> <item> [options]\n" +
            "  <player> - player name or Steam ID\n" +
            "  <item> - item prefab name, e.g. SwordIron\n" +
            "Options:\n" +
            ItemArguments.Usage +
            "Examples:\n" +
            "  give PlayerName SwordIron -count 2 -quality 3\n" +
            "  give PlayerName SwordIron -crafter \"Old Smith\" -crafter-id 12345\n" +
            "  give 76561198000000000 ShieldWood -variant 1 -nocrafter";

        protected override string OnHandle(ZNetPeer peer, ZDO zdo, CommandArgs args)
        {
            var item = args.GetString(1);
            var prefab = ObjectDB.instance.GetItemPrefab(item);
            if (prefab == null) return $"Cannot find prefab {item}";

            var itemData = prefab.GetComponent<ItemDrop>().m_itemData;
            var sharedItemData = itemData.m_shared;

            var itemArguments = new ItemArguments(Plugin.ServerChatName.Value);
            foreach (var (index, arg) in args.GetOptionalArguments())
            {
                if (!itemArguments.TryAdd(args, index, arg))
                    return $"Unknown argument: {arg}";
            }

            var validationError = itemArguments.Validate(sharedItemData, item);
            if (validationError != null) return validationError;

            IDisposable disposer = ListPool<ItemDrop>.Get(out var spawnedItems);

            var count = itemArguments.Count;
            ZNetView.StartGhostInit();
            var sb = new StringBuilder();
            var position = zdo.GetPosition();
            sb.AppendLine($"Spawning items on player {peer.GetPlayerInfo()} {position.ToDisplayFormat()}:");
            while (count > 0)
            {
                var newItemData = itemData.Clone();
                var stackSize = Math.Min(sharedItemData.m_maxStackSize, count);
                newItemData.m_dropPrefab = prefab;
                itemArguments.Apply(newItemData);

                var dropped = ItemDrop.DropItem(newItemData, stackSize, position, Quaternion.identity);
                spawnedItems.Add(dropped);

                count -= stackSize;

                sb.Append('-');
                ZDOInfoUtil.AppendInfo(dropped.m_nview.GetZDO(), sb);
                sb.AppendLine();
            }
            ZNetView.FinishGhostInit();

            foreach (var itemDrop in spawnedItems)
                Object.Destroy(itemDrop.gameObject);
            disposer.Dispose();

            return sb.ToString().TrimEnd();
        }
    }
}
