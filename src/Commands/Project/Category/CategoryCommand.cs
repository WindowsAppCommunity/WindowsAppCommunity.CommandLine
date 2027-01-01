using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Category;

/// <summary>
/// Wacsdk category command.
/// </summary>
public class CategoryCommand : Command
{    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryCommand"/> class.
    /// </summary>
    public CategoryCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> projectIdOption, Option<string> categoryOption)
        : base("category", "Category get and set commands.")
    {
        this.Subcommands.Add(new GetCategoryCommand(config, repoOption, projectIdOption));
        this.Subcommands.Add(new SetCategoryCommand(config, repoOption, projectIdOption, categoryOption));
    }
}
