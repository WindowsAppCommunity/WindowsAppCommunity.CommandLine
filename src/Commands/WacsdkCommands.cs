using System.CommandLine;
using WindowsAppCommunity.CommandLine.Repo;
using WindowsAppCommunity.CommandLine.Publisher;
using WindowsAppCommunity.CommandLine.User;
using WindowsAppCommunity.CommandLine.Project;

namespace WindowsAppCommunity.CommandLine;

/// <summary>
/// Commands for interacting with locally running Kubo nodes.
/// </summary>
public class WacsdkCommand : Command
{
    /// <summary>
    /// Creates a new instance of <see cref="WacsdkCommand"/>.
    /// </summary>
    public WacsdkCommand(WacsdkCommandConfig config) : base("wacsdk", "Commands for interacting with the Windows App Community SDK.")
    {
        this.Subcommands.Add(new WacsdkRepoCommands(config));

        var repoOption = new Option<string>(
            name: "--repo-id")
        {
            Required = true,
            Description = "The ID of the WACSDK repository.",
            DefaultValueFactory = x => "default",
        };

        this.Subcommands.Add(new WacsdkUserCommands(config, repoOption));
        this.Subcommands.Add(new WacsdkProjectCommands(config, repoOption));
        this.Subcommands.Add(new WacsdkPublisherCommands(config, repoOption));
    }
}
