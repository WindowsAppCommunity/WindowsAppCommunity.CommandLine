using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Publisher.ChildPublishers;

/// <summary>
/// Wacsdk child publishers command for Publisher.
/// </summary>
public class ChildPublishersCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChildPublishersCommand"/> class.
    /// </summary>
    public ChildPublishersCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> publisherIdOption, Option<string> roleIdOption, Option<string> roleNameOption, Option<string> roleDescriptionOption)
        : base("child-publishers", "Manages the child publishers of the Publisher.")
    {
        this.Subcommands.Add(new GetChildPublishersCommand(config, repoOption, idOption));
        this.Subcommands.Add(new AddChildPublisherCommand(config, repoOption, idOption, publisherIdOption, roleIdOption, roleNameOption, roleDescriptionOption));
        this.Subcommands.Add(new RemoveChildPublisherCommand(config, repoOption, idOption, publisherIdOption));
    }
}