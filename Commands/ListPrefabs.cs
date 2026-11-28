using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using ValheimRcon.Commands.Search;

namespace ValheimRcon.Commands
{
    internal class ListPrefabs : RconCommand
    {
        private static readonly (string Argument, string Label, PrefabComponentCriteria Criteria)[] TypeFilters =
        {
            ("-item", "item", new PrefabComponentCriteria(typeof(ItemDrop))),
            ("-character", "character", new PrefabComponentCriteria(typeof(Character))),
            ("-piece", "piece", new PrefabComponentCriteria(typeof(Piece))),
            ("-pickable", "pickable", new PrefabComponentCriteria(typeof(Pickable))),
            ("-container", "container", new PrefabComponentCriteria(typeof(global::Container))),
            ("-destructible", "destructible", new PrefabComponentCriteria(typeof(Destructible), typeof(MineRock), typeof(MineRock5))),
            ("-aoe", "aoe", new PrefabComponentCriteria(typeof(Aoe))),
            ("-projectile", "projectile", new PrefabComponentCriteria(typeof(Projectile))),
        };

        private readonly StringBuilder _builder = new StringBuilder();
        private readonly List<ISearchCriteria<GameObject>> _criterias = new List<ISearchCriteria<GameObject>>();
        private readonly List<ISearchCriteria<GameObject>> _typeCriterias = new List<ISearchCriteria<GameObject>>();

        public override string Command => "prefabs";

        public override string Description => "Lists prefabs filtered by name and type.";

        public override string Usage => "prefabs [options]\n" +
            "Options:\n" +
            "  -name <text> - prefab name or in-game name contains the text, e.g. sword or \"iron sword\"\n" +
            "  -exact - with -name, match the whole name only\n" +
            "  -item, -character, -piece, -pickable, -container, -destructible, -aoe, -projectile - prefab types, can be combined\n" +
            "  -type <itemType> - item type, implies -item\n" +
            $"Item types: {string.Join(", ", Enum.GetNames(typeof(ItemDrop.ItemData.ItemType)))}\n" +
            "Examples:\n" +
            "  prefabs -name sword -item\n" +
            "  prefabs -name \"iron sword\"\n" +
            "  prefabs -item -type Helmet\n" +
            "  prefabs -character -name troll";

        protected override string OnHandle(CommandArgs args)
        {
            string name = null;
            var exact = false;
            _criterias.Clear();
            _typeCriterias.Clear();

            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                switch (argument)
                {
                    case "-name":
                        name = args.GetString(index + 1);
                        break;
                    case "-exact":
                        exact = true;
                        break;
                    case "-type":
                        var typeName = args.GetString(index + 1);
                        if (!Enum.TryParse<ItemDrop.ItemData.ItemType>(typeName, true, out var parsedType))
                            return $"Unknown item type {typeName}. Available types: {string.Join(", ", Enum.GetNames(typeof(ItemDrop.ItemData.ItemType)))}";
                        _criterias.Add(new ItemTypeCriteria(parsedType));
                        break;
                    default:
                        var filterIndex = Array.FindIndex(TypeFilters, f => f.Argument == argument);
                        if (filterIndex < 0)
                            return $"Unknown argument: {argument}";
                        _typeCriterias.Add(TypeFilters[filterIndex].Criteria);
                        break;
                }
            }

            if (_typeCriterias.Count > 0)
                _criterias.Add(new AnyCriteria<GameObject>(_typeCriterias.ToArray()));
            if (name != null)
                _criterias.Add(new NameCriteria<GameObject>(name, exact, p => p.name, GetDisplayName));

            var prefabs = ZNetScene.instance.m_prefabs
                .Where(p => p != null && _criterias.IsMatchAll(p))
                .OrderBy(p => p.name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (prefabs.Count == 0)
                return "No prefabs found.";

            _builder.Clear();
            _builder.AppendLine($"Found {prefabs.Count} prefabs:");
            foreach (var prefab in prefabs)
            {
                _builder.Append($"- {prefab.name}");
                var labels = GetLabels(prefab);
                if (labels.Length > 0)
                    _builder.Append($" [{labels}]");
                var displayName = GetDisplayName(prefab);
                if (!string.IsNullOrEmpty(displayName))
                    _builder.Append($" {displayName}");
                _builder.AppendLine();
            }
            return _builder.ToString();
        }

        private static string GetLabels(GameObject prefab)
        {
            var labels = new List<string>();
            foreach (var (_, label, criteria) in TypeFilters)
            {
                if (!criteria.IsMatch(prefab))
                    continue;

                var itemType = label == "item" ? GetItemType(prefab) : null;
                labels.Add(itemType.HasValue ? $"{label}:{itemType.Value}" : label);
            }
            return string.Join(", ", labels);
        }

        private static ItemDrop.ItemData.ItemType? GetItemType(GameObject prefab)
        {
            var itemDrop = prefab.GetComponent<ItemDrop>();
            return itemDrop != null ? itemDrop.m_itemData.m_shared.m_itemType : (ItemDrop.ItemData.ItemType?)null;
        }

        private static string GetDisplayName(GameObject prefab)
        {
            string name = null;
            if (prefab.TryGetComponent<ItemDrop>(out var itemDrop))
                name = itemDrop.m_itemData.m_shared.m_name;
            else if (prefab.TryGetComponent<Character>(out var character))
                name = character.m_name;
            else if (prefab.TryGetComponent<Piece>(out var piece))
                name = piece.m_name;

            if (string.IsNullOrEmpty(name))
                return null;

            return Localization.instance != null ? Localization.instance.Localize(name) : name;
        }
    }
}
