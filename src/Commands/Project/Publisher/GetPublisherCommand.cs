using System.CommandLine;
using OwlCore.Diagnostics;
using OwlCore.Storage;
using WindowsAppCommunity.Sdk;
using WindowsAppCommunity.Sdk.Nomad;

namespace WindowsAppCommunity.CommandLine.Project.Publisher;

/// <summary>
/// Wacsdk get publisher command.
/// </summary>
public class GetPublisherCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetPublisherCommand"/> class.
    /// </summary>
    public GetPublisherCommand(WacsdkCommandConfig config, Option<string> repoOption, Option<string> idOption)
        : base("get", "Gets the publisher for the project.")
    {
        this.Options.Add(repoOption);
        this.Options.Add(idOption);

        this.SetAction(x => InvokeAsync(x.GetRequiredValue(repoOption), x.GetRequiredValue(idOption)));
        this.Config = config;
    }

    protected WacsdkCommandConfig Config { get; set; }
    public async Task InvokeAsync(string repo, string id)
    {
        var project = await GetProjectAsync(repo, id, Config.CancellationToken);
        Logger.LogInformation($"{nameof(project.Id)}: {project.Id}");

        var publisher = await project.GetPublisherAsync(Config.CancellationToken);
        Logger.LogInformation($"Publisher: {publisher?.Id ?? "None"}");
    }

    public async Task<IReadOnlyProject> GetProjectAsync(string repoId, string projectId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var repoFolder = (IModifiableFolder)await Config.RepositoryStorage.CreateFolderAsync(repoId, overwrite: false, cancellationToken);
        var repoSettings = new WacsdkNomadSettings(repoFolder);
        await repoSettings.LoadAsync(cancellationToken);

        var repositoryContainer = new RepositoryContainer(Config.KuboOptions, Config.Client, repoSettings.ManagedKeys, repoSettings.ManagedUserConfigs, repoSettings.ManagedProjectConfigs, repoSettings.ManagedPublisherConfigs);
        var project = await repositoryContainer.ProjectRepository.GetAsync(projectId, cancellationToken);

        return project;
    }
}