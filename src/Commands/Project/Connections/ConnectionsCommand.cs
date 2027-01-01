using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Connections;

/// <summary>
/// Wacsdk connections command for Project.
/// </summary>
public class ConnectionsCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConnectionsCommand"/> class.
    /// </summary>
    public ConnectionsCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> connectionIdOption, Option<string> connectionValueOption)
        : base("connections", "Manages the connections of the Project.")
    {
        this.Subcommands.Add(new GetConnectionsCommand(config, repoOption, idOption));
        this.Subcommands.Add(new AddConnectionCommand(config, repoOption, idOption, connectionIdOption, connectionValueOption));
        this.Subcommands.Add(new RemoveConnectionCommand(config, repoOption, idOption, connectionIdOption));
    }
}