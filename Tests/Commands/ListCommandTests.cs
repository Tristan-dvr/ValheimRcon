using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ValheimRcon.Commands;
using ValheimRcon.Core;

namespace ValheimRcon.Tests.Commands
{
    [TestFixture]
    public class ListCommandTests
    {
        [Test]
        public void List_AllPluginCommands_FitsIntoRconPacket()
        {
            var commands = CreatePluginCommands();
            commands.Add(new ListCommand(commands));

            var text = commands.Last().HandleCommandAsync(new CommandArgs(Array.Empty<string>())).Result.Text;
            var payloadSize = RconPacket.GetPayloadSize(text);
            TestContext.WriteLine($"list output: {payloadSize}/{RconPacket.MaxPayloadSize} bytes, {commands.Count} commands");

            Assert.That(payloadSize, Is.LessThanOrEqualTo(RconPacket.MaxPayloadSize),
                $"list output is {payloadSize} bytes for {commands.Count} commands, limit is {RconPacket.MaxPayloadSize}");
        }

        private static List<IRconCommand> CreatePluginCommands()
        {
            Type[] types;
            try
            {
                types = typeof(Plugin).Assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                // Game types with default interface methods cannot be loaded on .NET Framework.
                types = e.Types;
            }

            return RconCommandsUtil.GetCommandTypes(types)
                .Select(t => (IRconCommand)Activator.CreateInstance(t))
                .ToList();
        }
    }
}
