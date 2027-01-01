using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.AccentColor;

/// <summary>
/// Wacsdk accent color command for Project.
/// </summary>
public class AccentColorCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AccentColorCommand"/> class.
    /// </summary>
    public AccentColorCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> valueOption)
        : base("accent-color", "Manages the accent color of the Project.")
    {
        this.Subcommands.Add(new GetAccentColorCommand(config, repoOption, idOption));
        this.Subcommands.Add(new SetAccentColorCommand(config, repoOption, idOption, valueOption));
    }
}