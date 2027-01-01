using System.CommandLine;

namespace WindowsAppCommunity.CommandLine.Publisher.Images;

/// <summary>
/// Wacsdk entity images command for Publisher.
/// </summary>
public class EntityImagesCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EntityImagesCommand"/> class.
    /// </summary>
    public EntityImagesCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption, Option<string> imagePathOption, Option<string> requiredImageIdOption, Option<string?> optionalImageIdOption, Option<string?> imageNameOption)
        : base("images", "Manages the images of the Publisher.")
    {
        this.Subcommands.Add(new GetImagesCommand(config, repoOption, idOption));
        this.Subcommands.Add(new AddImageCommand(config, repoOption, idOption, imagePathOption, optionalImageIdOption, imageNameOption));
        this.Subcommands.Add(new RemoveImageCommand(config, repoOption, idOption, requiredImageIdOption));
    }
}