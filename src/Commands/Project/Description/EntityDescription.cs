using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Description;

/// <summary>
/// Wacsdk entity description command for Project.
/// </summary>
public class EntityDescription : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EntityDescription"/> class.
    /// </summary>
    public EntityDescription(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> valueOption)
        : base("description", "Manages the description of the Project.")
    {
        this.Subcommands.Add(new GetEntityDescriptionCommand(config, repoOption, idOption));
        this.Subcommands.Add(new SetEntityDescriptionCommand(config, repoOption, idOption, valueOption));
    }
}