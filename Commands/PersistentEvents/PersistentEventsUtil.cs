using System;
using System.Linq;

namespace ValheimRcon.Commands.PersistentEvents
{
    internal static class PersistentEventsUtil
    {
        public static string GetEventNames()
        {
            return string.Join(", ", PersistentEventSystem.instance.m_possibleEvents.Select(e => e.internalName));
        }

        public static int FindEventIndex(string name)
        {
            return PersistentEventSystem.instance.m_possibleEvents
                .FindIndex(e => string.Equals(e.internalName, name, StringComparison.OrdinalIgnoreCase));
        }

        public static string FormatActiveEvent(PersistentEventSystem.ActivePersistentEvent activeEvent)
        {
            var text = $"[{activeEvent.eventId}] {activeEvent.internalName} {activeEvent.position.ToDisplayFormat()} " +
                $"zone {ZoneSystem.GetZone(activeEvent.position).ToDisplayFormat()} radius {activeEvent.radius.ToDisplayFormat()}";

            if (activeEvent.duration > 0)
            {
                var remaining = activeEvent.startTime + activeEvent.duration - ZNet.instance.GetTimeSeconds();
                text += $" ends in {Math.Max(remaining, 0):0}s";
            }
            return text;
        }
    }
}
