using System.Text;

namespace ValheimRcon.Commands.PersistentEvents
{
    internal class ListPersistentEvents : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "persistentEvents";

        public override string Description => "Shows available and active persistent world events.";

        public override string Usage => "persistentEvents\n" +
            "Persistent events are long-lasting world areas with their own position and radius, several of them can be active at once.\n" +
            "Available events show how many can be active at the same time and their duration.\n" +
            "Active events show the event id used by stopPersistentEvent, position, zone, radius and time left.";

        protected override string OnHandle(CommandArgs args)
        {
            var system = PersistentEventSystem.instance;
            _builder.Clear();

            _builder.AppendLine($"Available events: {system.m_possibleEvents.Count}");
            foreach (var possibleEvent in system.m_possibleEvents)
            {
                _builder.Append($"- {possibleEvent.internalName}");
                _builder.Append(possibleEvent.maxConcurrent > 0 ? $" max active {possibleEvent.maxConcurrent}" : " max active unlimited");
                if (possibleEvent.hasDuration)
                    _builder.Append($" duration {possibleEvent.minDurationInSeconds:0}-{possibleEvent.maxDurationInSeconds:0}s");
                _builder.AppendLine();
            }

            var activeEvents = system.m_activePersistentEvents.list;
            _builder.AppendLine($"Active events: {activeEvents.Count}");
            foreach (var activeEvent in activeEvents)
            {
                _builder.AppendLine($"- {PersistentEventsUtil.FormatActiveEvent(activeEvent)}");
            }

            return _builder.ToString();
        }
    }
}
