using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Links;

/// <summary>
/// Wacsdk links command for Project.
/// </summary>
public class LinksCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LinksCommand"/> class.
    /// </summary>
    public LinksCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> linkIdOption, Option<string> nameOption, Option<string> urlOption, Option<string> descriptionOption)
        : base("links", "Manages the links of the Project.")
    {
        this.Subcommands.Add(new GetLinkCommand(config, repoOption, idOption));
        this.Subcommands.Add(new AddLinkCommand(config, repoOption, idOption, linkIdOption, nameOption, urlOption, descriptionOption));
        this.Subcommands.Add(new RemoveLinkCommand(config, repoOption, idOption, linkIdOption));
    }
}