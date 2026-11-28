using BepInEx;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ValheimRcon.Commands
{
    internal class ServerLogs : IRconCommand
    {
        private const int DefaultLinesToDisplay = 10;
        private readonly StringBuilder _builder = new StringBuilder();

        public string Command => "logs";

        public string Description => "Shows the latest server log lines.";

        public string Usage => "logs [-lines <count>]\n" +
            "Options:\n" +
            $"  -lines <count> - number of lines to show (default: {DefaultLinesToDisplay})\n" +
            "The full log file is attached to the Discord message if a webhook is configured.";

        public Task<CommandResult> HandleCommandAsync(CommandArgs args)
        {
            var sourcePath = Path.Combine(Paths.BepInExRootPath, "LogOutput.log");
            if (!File.Exists(sourcePath)) return Task.FromResult(CommandResult.WithText("No logs"));

            var linesCount = DefaultLinesToDisplay;
            var optionalArgs = args.GetOptionalArguments();
            foreach (var arg in optionalArgs)
            {
                switch (arg.Argument)
                {
                    case "-lines":
                        linesCount = args.GetInt(arg.Index + 1);
                        break;
                }
            }

            var targetPath = Path.Combine(Paths.CachePath, "LogOutput.log");
            File.Copy(sourcePath, targetPath, true);
            var lines = File.ReadAllLines(targetPath);
            var startIndex = Math.Max(lines.Length - linesCount, 0);

            _builder.Clear();
            for (var i = startIndex; i < lines.Length; i++)
            {
                _builder.AppendLine(lines[i]);
            }

            return Task.FromResult(new CommandResult
            {
                Text = _builder.ToString().Trim('\n'),
                AttachedFilePath = targetPath,
            });
        }
    }
}
