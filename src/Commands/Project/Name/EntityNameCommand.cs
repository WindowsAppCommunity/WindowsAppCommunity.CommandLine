using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Name;

/// <summary>
/// Wacsdk entity name command for Project.
/// </summary>
public class EntityNameCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNameCommand"/> class.
    /// </summary>
    public EntityNameCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> valueOption)
        : base("name", "Manages the name of the Project.")
    {
        this.Subcommands.Add(new GetEntityNameCommand(config, repoOption, idOption));
        this.Subcommands.Add(new SetEntityNameCommand(config, repoOption, idOption, valueOption));
    }
}