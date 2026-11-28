using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using ValheimRcon.Commands.Search;

namespace ValheimRcon.Commands
{
    internal class FindLocation : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();
        private readonly List<ISearchCriteria<ZoneSystem.LocationInstance>> _criterias = new List<ISearchCriteria<ZoneSystem.LocationInstance>>();

        public override string Command => "findLocation";

        public override string Description => "Finds locations in the world by name.";

        public override string Usage => "findLocation <name> [options]\n" +
            "  <name> - location name or part of it, e.g. Vendor_BlackForest or crypt\n" +
            "Options:\n" +
            "  -exact - match the whole name only\n" +
            "  -near <x> <z> <radius> - within a radius around a point, sorted by distance\n" +
            "  -placed - only locations that are already generated\n" +
            "Examples:\n" +
            "  findLocation Vendor_BlackForest\n" +
            "  findLocation crypt -near 0 0 2000 -placed";

        protected override string OnHandle(CommandArgs args)
        {
            var name = args.GetString(0);
            if (name.StartsWith("-"))
                return "Location name is required.";

            var exact = false;
            LocationNearCriteria? near = null;
            _criterias.Clear();
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                switch (argument)
                {
                    case "-exact":
                        exact = true;
                        break;
                    case "-placed":
                        _criterias.Add(new LocationPlacedCriteria());
                        break;
                    case "-near":
                        near = new LocationNearCriteria(
                            new Vector2(args.GetFloat(index + 1), args.GetFloat(index + 2)),
                            args.GetFloat(index + 3));
                        _criterias.Add(near.Value);
                        break;
                    default:
                        return $"Unknown argument: {argument}";
                }
            }
            _criterias.Add(new NameCriteria<ZoneSystem.LocationInstance>(name, exact, GetName));

            var locations = ZoneSystem.instance.m_locationInstances
                .Where(pair => _criterias.IsMatchAll(pair.Value))
                .ToList();

            if (locations.Count == 0)
                return "No locations found.";

            var sorted = near.HasValue
                ? locations.OrderBy(l => near.Value.GetDistance(l.Value))
                : locations.OrderBy(l => GetName(l.Value)).ThenBy(l => l.Value.m_position.x).ThenBy(l => l.Value.m_position.z);

            _builder.Clear();
            _builder.AppendLine($"Found {locations.Count} locations:");
            foreach (var pair in sorted)
            {
                var location = pair.Value;
                _builder.Append($"- {GetName(location)} {location.m_position.ToDisplayFormat()} zone {pair.Key.ToDisplayFormat()}");
                if (location.m_placed)
                    _builder.Append(" placed");
                if (near.HasValue)
                    _builder.Append($" dist {near.Value.GetDistance(location).ToDisplayFormat()}");
                _builder.AppendLine();
            }
            return _builder.ToString();
        }

        private static string GetName(ZoneSystem.LocationInstance location)
        {
            return location.m_location?.m_prefabName;
        }
    }
}
