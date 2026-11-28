using System;
using System.Threading.Tasks;

namespace ValheimRcon.Commands
{
    internal class ActionCommand : IRconCommand
    {
        public string Command { get; }

        public string Description { get; }

        public string Usage { get; }

        private readonly Func<CommandArgs, CommandResult> _execute;

        public ActionCommand(string command, string description, string usage, Func<CommandArgs, CommandResult> execute)
        {
            Command = command;
            _execute = execute;
            Description = description;
            Usage = usage;
        }

        public Task<CommandResult> HandleCommandAsync(CommandArgs args)
        {
            return Task.FromResult(_execute(args));
        }
    }
}
