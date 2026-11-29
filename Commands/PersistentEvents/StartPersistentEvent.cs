using System.Linq;

namespace ValheimRcon.Commands.PersistentEvents
{
    internal class StartPersistentEvent : RconCommand
    {
        public override string Command => "startPersistentEvent";

        public override string Description => "Starts a persistent world event.";

        public override string Usage => "startPersistentEvent <name>\n" +
            "  <name> - event name (see persistentEvents)\n" +
            "The game picks a suitable place for the event by itself, the position cannot be set.\n" +
            "The event is not started if the limit of active events of this type is reached or no place is found.\n" +
            "Example:\n" +
            "  startPersistentEvent jotun_invasion";

        protected override string OnHandle(CommandArgs args)
        {
            var name = args.GetString(0);
            var index = PersistentEventsUtil.FindEventIndex(name);
            if (index < 0)
                return $"Unknown event {name}. Available events: {PersistentEventsUtil.GetEventNames()}";

            var system = PersistentEventSystem.instance;
            var possibleEvent = system.m_possibleEvents[index];
            var activeEvents = system.m_activePersistentEvents.list;
            var activeCount = activeEvents.Count(e => e.sourceEventId == index);
            if (possibleEvent.maxConcurrent > 0 && activeCount >= possibleEvent.maxConcurrent)
                return $"Event {possibleEvent.internalName} already has {activeCount} active instances (max {possibleEvent.maxConcurrent}).";

            var existingIds = activeEvents.Select(e => e.eventId).ToList();
            ZRoutedRpc.instance.InvokeRoutedRPC("RequestStartEvent", index);

            var started = activeEvents.FirstOrDefault(e => !existingIds.Contains(e.eventId));
            return started != null
                ? $"Started persistent event {PersistentEventsUtil.FormatActiveEvent(started)}"
                : $"Could not find a place for the event {possibleEvent.internalName}.";
        }
    }
}
