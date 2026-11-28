using System.Text;

namespace ValheimRcon.Commands.GlobalKeys
{
    internal class PrintGlobalKeysCommand : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "globalKeys";

        public override string Description => "Prints all global keys and world modifier keys.";

        public override string Usage => "globalKeys [-detailed]\n" +
            "Prints two lists:\n" +
            "  Current Keys - all global keys active in the world, with values\n" +
            "  Server Option Keys - world modifier keys saved in the world settings\n" +
            "Options:\n" +
            "  -detailed - also print each key value separately and the known key types";

        protected override string OnHandle(CommandArgs args)
        {
            var detailed = false;
            foreach (var (_, argument) in args.GetOptionalArguments())
            {
                switch (argument)
                {
                    case "-detailed":
                        detailed = true;
                        break;
                    default:
                        return $"Unknown argument: {argument}";
                }
            }

            var zoneSystem = ZoneSystem.instance;
            var keys = zoneSystem.GetGlobalKeys();
            _builder.Clear();
            _builder.AppendLine($"Current Keys: {keys.Count}");
            foreach (var key in keys)
            {
                _builder.AppendLine($"  {key}");
            }

            var serverOptionKeys = ZNet.World.m_startingGlobalKeys;
            _builder.AppendLine($"Server Option Keys: {serverOptionKeys.Count}");
            foreach (var key in serverOptionKeys)
            {
                _builder.AppendLine($"  {key}");
            }

            if (detailed)
            {
                _builder.AppendLine($"Current Keys Values: {zoneSystem.m_globalKeysValues.Count}");
                foreach (var pair in zoneSystem.m_globalKeysValues)
                {
                    _builder.AppendLine($"  {pair.Key}: {pair.Value}");
                }

                _builder.AppendLine($"Current Keys Enums: {zoneSystem.m_globalKeysEnums.Count}");
                foreach (var key in zoneSystem.m_globalKeysEnums)
                {
                    _builder.AppendLine($"  {key}");
                }
            }

            return _builder.ToString().TrimEnd();
        }
    }
}
