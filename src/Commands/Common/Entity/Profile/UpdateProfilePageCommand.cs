using OwlCore.Diagnostics;
using OwlCore.Storage;
using OwlCore.Storage.System.IO;
using System.CommandLine;
using WindowsAppCommunity.Sdk;

namespace WindowsAppCommunity.CommandLine.Common.Profile;

/// <summary>
/// Wacsdk update profile page command.
/// </summary>
public abstract class UpdateProfilePageCommand<TEntity> : Command
    where TEntity : IReadOnlyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProfilePageCommand{TEntity}"/> class.
    /// </summary>
    public UpdateProfilePageCommand(WacsdkCommandConfig config, string entityType, Option<string> repoOption, Option<string> idOption, Option<string> templatePathOption, Option<string> outputFileNameOption)
        : base("page", $"Regenerates the static profile page for {entityType}.")
    {
        this.Options.Add(repoOption);
        this.Options.Add(idOption);
        this.Options.Add(templatePathOption);
        this.Options.Add(outputFileNameOption);

        this.SetAction(x => InvokeAsync(x.GetRequiredValue(repoOption), x.GetRequiredValue(idOption), x.GetRequiredValue(templatePathOption), x.GetRequiredValue(outputFileNameOption)));
        this.Config = config;
    }

    protected WacsdkCommandConfig Config { get; init; }

    /// <inheritdoc/>
    public async Task InvokeAsync(string repoId, string entityId, string templatePath, string outputFileName)
    {
        var cancellationToken = Config.CancellationToken;
        cancellationToken.ThrowIfCancellationRequested();

        Logger.LogInformation($"Getting entity");
        var entity = await GetEntityAsync(repoId, entityId, cancellationToken);
        Logger.LogInformation($"Got {nameof(entity.Id)}: {entity.Id}");

        var thisRepoStorage = (IModifiableFolder)await Config.RepositoryStorage.CreateFolderAsync(repoId, overwrite: false, cancellationToken: cancellationToken);
        var thisEntityFolder = (IModifiableFolder)await thisRepoStorage.CreateFolderAsync(entityId, cancellationToken: cancellationToken);
        var outputFolder = (IModifiableFolder)await thisEntityFolder.CreateFolderAsync("profile", cancellationToken: cancellationToken);
        Logger.LogInformation($"Generating profile page in {outputFolder.Id}");

        var templateFile = new SystemFile(templatePath);
        //
    }

    public abstract Task<TEntity> GetEntityAsync(string repoId, string entityId, CancellationToken cancellationToken);
}
