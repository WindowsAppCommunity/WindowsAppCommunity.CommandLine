using WindowsAppCommunity.Sdk;

namespace WindowsAppCommunity.Commandline.Profiles.Models;

/// <summary>
/// A model representing a User entity with all remote information fetched.
/// </summary>
public record User
{
    /// <summary>
    /// Common information about this entity.
    /// </summary>
    public required Entity Entity { get; init; }
    
    public required List<PublisherRole> PublisherRoles { get; init; }
    
    public required List<ProjectRole> ProjectRoles { get; init; }
    
    public static async Task<User> CreateAsync(IReadOnlyUser sdkUser, CancellationToken token = default)
    {
        return new User
        {
            Entity = await Entity.CreateAsync(sdkUser, token),
            PublisherRoles = await PublisherRole.CreateAsync(sdkUser.GetPublishersAsync(token), token),
            ProjectRoles = await ProjectRole.CreateAsync(sdkUser, token),
        };
    }
}