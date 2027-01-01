using System.CommandLine;
using OwlCore.Diagnostics;
using WindowsAppCommunity.Sdk;

namespace WindowsAppCommunity.CommandLine.Common.Entity.ExtendedDescription;

/// <summary>
/// Wacsdk set entity extended description command.
/// </summary>
public abstract class SetEntityExtendedDescriptionCommand : Command
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SetEntityExtendedDescriptionCommand"/> class.
    /// </summary>
    public SetEntityExtendedDescriptionCommand(WacsdkCommandConfig config, string entityType, Option<string> repoOption, Option<string> idOption, Option<string> valueOption)
        : base("set", $"Sets the extended description for the {entityType}.")
    {
        this.Options.Add(repoOption);
        this.Options.Add(idOption);
        this.Options.Add(valueOption);

        this.SetAction(x => InvokeAsync(x.GetRequiredValue(repoOption), x.GetRequiredValue(idOption), x.GetRequiredValue(valueOption)));
        this.Config = config;
    }

    protected WacsdkCommandConfig Config { get; init; }

    public async Task InvokeAsync(string repo, string id, string value)
    {
        var cancellationToken = Config.CancellationToken;
        cancellationToken.ThrowIfCancellationRequested();

        Logger.LogInformation($"Getting modifiable entity");
        var entity = await GetModifiableEntityAsync(repo, id, cancellationToken);
        Logger.LogInformation($"Got {nameof(entity.Id)}: {entity.Id}");

        Logger.LogInformation($"Updating {nameof(entity.ExtendedDescription)}: {value}");
        await entity.UpdateExtendedDescriptionAsync(value, cancellationToken);

        await PublishAsync(entity, cancellationToken);
    }

    public abstract Task<IModifiableEntity> GetModifiableEntityAsync(string repoId, string entityId, CancellationToken cancellationToken);

    public abstract Task PublishAsync(IModifiableEntity entity, CancellationToken cancellationToken);
}