using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Project.Features;

/// <summary>
/// Wacsdk features command.
/// </summary>
public class FeaturesCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeaturesCommand"/> class.
    /// </summary>
    public FeaturesCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> projectIdOption, Option<string> featureOption)
        : base("features", "Features get, add and remove commands.")
    {
        this.Subcommands.Add(new GetFeaturesCommand(config, repoOption, projectIdOption));
        this.Subcommands.Add(new AddFeatureCommand(config, repoOption, projectIdOption, featureOption));
        this.Subcommands.Add(new RemoveFeatureCommand(config, repoOption, projectIdOption, featureOption));
    }
}