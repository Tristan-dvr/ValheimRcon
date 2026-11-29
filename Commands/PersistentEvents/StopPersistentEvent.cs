namespace ValheimRcon.Commands.PersistentEvents
{
    internal class StopPersistentEvent : RconCommand
    {
        public override string Command => "stopPersistentEvent";

        public override string Description => "Stops an active persistent world event.";

        public override string Usage => "stopPersistentEvent <id>\n" +
            "  <id> - active event id shown by persistentEvents\n" +
            "Example:\n" +
            "  stopPersistentEvent 3";

        protected override string OnHandle(CommandArgs args)
        {
            var id = args.GetInt(0);
            var activeEvent = PersistentEventSystem.instance.m_activePersistentEvents.list.Find(e => e.eventId == id);
            if (activeEvent == null)
                return $"No active persistent event with id {id}. Use persistentEvents to see active events.";

            var description = PersistentEventsUtil.FormatActiveEvent(activeEvent);
            ZRoutedRpc.instance.InvokeRoutedRPC("RequestStopEvent", id);
            return $"Stopped persistent event {description}";
        }
    }
}
