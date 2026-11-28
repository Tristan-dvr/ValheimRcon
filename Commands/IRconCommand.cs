using System.Threading.Tasks;
using ValheimRcon.Commands;

namespace ValheimRcon
{
    public interface IRconCommand
    {
        string Command { get; }
        string Description { get; }
        string Usage { get; }
        Task<CommandResult> HandleCommandAsync(CommandArgs args);
    }
}
