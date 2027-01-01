using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Repo
{
    /// <summary>
    /// Wacsdk repo commands.
    /// </summary>
    public class WacsdkRepoCommands : Command
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WacsdkRepoCommands"/> class.
        /// </summary>
        public WacsdkRepoCommands(WacsdkCommandConfig config)
            : base("repo", "Manage WACSDK repositories.")
        {
            var idOption = new Option<string>(
                name: "--id")
            {
                Description = "The ID of the repository.",
                Required = true,
            };

            this.Subcommands.Add(new WacsdkRepoListCommand(config));
            this.Subcommands.Add(new WacsdkRepoGetCommand(config, idOption));
            this.Subcommands.Add(new WacsdkRepoCreateCommand(config, idOption));
            this.Subcommands.Add(new WacsdkRepoDeleteCommand(config, idOption));
        }
    }
}
