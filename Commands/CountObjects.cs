using System.Collections.Generic;
using System.Linq;
using System.Text;
using ValheimRcon.Commands.Search;

namespace ValheimRcon.Commands
{
    internal class CountObjects : RconCommand
    {
        private readonly List<ISearchCriteria<ZDO>> _criterias = new List<ISearchCriteria<ZDO>>();
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "countObjects";

        public override string Description => "Counts objects in the world grouped by prefab or zone.";

        public override string Usage => "countObjects <criteria> [-zones]\n" +
            "Criteria (at least one, objects must match all of them):\n" +
            ZdoCriteriaArguments.Usage +
            "Options:\n" +
            "  -zones - group by zone instead of prefab\n" +
            "Groups are sorted by object count, largest first.\n" +
            "Examples:\n" +
            "  countObjects -near 100 50 200 100\n" +
            "  countObjects -prefab Wood -zones\n" +
            "  countObjects -creator 193029";

        protected override string OnHandle(CommandArgs args)
        {
            _criterias.Clear();
            var byZone = false;
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                if (ZdoCriteriaArguments.TryAdd(args, index, argument, _criterias))
                    continue;

                switch (argument)
                {
                    case "-zones":
                        byZone = true;
                        break;
                    default:
                        return $"Unknown argument: {argument}";
                }
            }

            if (_criterias.Count == 0)
                return "At least one criteria must be provided.";

            var objects = ZDOMan.instance.m_objectsByID.Values
                .Where(zdo => _criterias.IsMatchAll(zdo))
                .ToList();

            if (objects.Count == 0)
                return "No objects found matching the provided criteria.";

            var groups = byZone
                ? objects
                    .GroupBy(zdo => ZoneSystem.GetZone(zdo.GetPosition()))
                    .Select(g => (Name: g.Key.ToDisplayFormat(), Count: g.Count()))
                : objects
                    .GroupBy(zdo => zdo.GetPrefab())
                    .Select(g => (Name: ZdoUtils.GetPrefabName(g.Key), Count: g.Count()));
            var sorted = groups
                .OrderByDescending(g => g.Count)
                .ThenBy(g => g.Name)
                .ToList();

            _builder.Clear();
            _builder.AppendLine($"Found {objects.Count} objects, {sorted.Count} {(byZone ? "zones" : "prefabs")}:");
            foreach (var (name, count) in sorted)
            {
                _builder.AppendLine($"- {name}: {count}");
            }
            return _builder.ToString();
        }
    }
}
