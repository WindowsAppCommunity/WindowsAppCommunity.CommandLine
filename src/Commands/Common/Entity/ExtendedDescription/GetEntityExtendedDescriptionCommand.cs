using System.CommandLine;
using OwlCore.Diagnostics;
using WindowsAppCommunity.Sdk;

namespace WindowsAppCommunity.CommandLine.Common.Entity.ExtendedDescription;

/// <summary>
/// Wacsdk get entity extended description command.
/// </summary>
public abstract class GetEntityExtendedDescriptionCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetEntityExtendedDescriptionCommand"/> class.
    /// </summary>
    public GetEntityExtendedDescriptionCommand(WacsdkCommandConfig config, string entityType, Option<string> repoOption, Option<string> idOption)
        : base("get", $"Gets the extended description for the {entityType}.")
    {
        this.Options.Add(repoOption);
        this.Options.Add(idOption);

        this.SetAction(x => InvokeAsync(x.GetRequiredValue(repoOption), x.GetRequiredValue(idOption)));
        this.Config = config;
    }

    protected WacsdkCommandConfig Config { get; init; }

    public async Task InvokeAsync(string repo, string id)
    {
        var cancellationToken = Config.CancellationToken;
        cancellationToken.ThrowIfCancellationRequested();

        Logger.LogInformation($"Getting entity");
        var entity = await GetEntityAsync(repo, id, cancellationToken);
        Logger.LogInformation($"Got {nameof(entity.Id)}: {entity.Id}");
        Logger.LogInformation($"{nameof(entity.ExtendedDescription)}: {entity.ExtendedDescription}");
    }

    public abstract Task<IReadOnlyEntity> GetEntityAsync(string repoId, string entityId, CancellationToken cancellationToken);
}