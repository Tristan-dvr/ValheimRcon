using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ValheimRcon.Commands
{
    [Exclude]
    internal class ListCommand : RconCommand
    {
        private readonly IEnumerable<IRconCommand> _commands;
        private readonly StringBuilder _builder = new StringBuilder();

        public ListCommand(IEnumerable<IRconCommand> commands)
        {
            _commands = commands;
        }

        public override string Command => "list";

        public override string Description => "Prints all available commands.";

        protected override string OnHandle(CommandArgs args)
        {
            _builder.Clear();
            _builder.AppendLine($"Use `<command> {RconCommandsUtil.HelpArgument}` to see usage details.");
            _builder.AppendLine("Available commands:");
            foreach (var command in _commands.OrderBy(c => c.Command, StringComparer.OrdinalIgnoreCase))
            {
                _builder.AppendLine($"{command.Command} - {command.Description}");
            }
            return _builder.ToString();
        }
    }
}
