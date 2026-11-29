using System.Linq;
using System.Text;
using UnityEngine;

namespace ValheimRcon.Commands
{
    internal class WorldInfo : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "worldInfo";

        public override string Description => "Shows biome, height and world details at a point.";

        public override string Usage => "worldInfo <x> <z>\n" +
            "Shows for the point:\n" +
            "  zone and distance from the world center\n" +
            "  biome, whether the point is on the biome edge, biome sector and its modifiers\n" +
            "  terrain height from world generation (player terrain changes are not included) and water level\n" +
            "  whether the zone is generated, the location in this zone and an active persistent event at the point\n" +
            "Example:\n" +
            "  worldInfo 1200 -350";

        protected override string OnHandle(CommandArgs args)
        {
            var x = args.GetFloat(0);
            var z = args.GetFloat(1);

            var generator = WorldGenerator.instance;
            var zoneSystem = ZoneSystem.instance;
            var height = generator.GetHeight(x, z);
            var point = new Vector3(x, height, z);
            var zone = ZoneSystem.GetZone(point);
            var waterLevel = zoneSystem.m_waterLevel;

            _builder.Clear();
            _builder.AppendLine($"Point: ({x.ToDisplayFormat()} {z.ToDisplayFormat()}) zone {zone.ToDisplayFormat()}");
            _builder.AppendLine($"Distance from center: {new Vector2(x, z).magnitude.ToDisplayFormat()}");
            _builder.AppendLine($"Biome: {generator.GetBiome(x, z)} ({generator.GetBiomeArea(point)})");

            var sector = generator.GetBiomeSector(point);
            var modifiers = sector.AltBiomes.Count > 0
                ? string.Join(", ", sector.AltBiomes.Select(a => a.m_name))
                : "none";
            _builder.AppendLine($"Biome sector: {sector.GetName()} modifiers: {modifiers}");

            _builder.Append($"Height: {height.ToDisplayFormat()} water level: {waterLevel.ToDisplayFormat()}");
            if (height < waterLevel)
                _builder.Append($" (underwater, depth {(waterLevel - height).ToDisplayFormat()})");
            _builder.AppendLine();

            _builder.AppendLine($"Zone generated: {(zoneSystem.IsZoneGenerated(zone) ? "yes" : "no")}");

            if (zoneSystem.m_locationInstances.TryGetValue(zone, out var location))
            {
                _builder.AppendLine($"Location: {location.m_location?.m_prefabName} {location.m_position.ToDisplayFormat()}{(location.m_placed ? " placed" : "")}");
            }
            else
            {
                _builder.AppendLine("Location: none");
            }

            var persistentEvent = PersistentEventSystem.instance.GetActiveEvent(point);
            _builder.Append($"Persistent event: {(persistentEvent != null ? persistentEvent.internalName : "none")}");

            return _builder.ToString();
        }
    }
}
