using System.CommandLine;
using CommunityToolkit.Diagnostics;
using WindowsAppCommunity.CommandLine.Publisher.Name;
using WindowsAppCommunity.CommandLine.Publisher.Description;
using WindowsAppCommunity.CommandLine.Publisher.ExtendedDescription;
using WindowsAppCommunity.CommandLine.Publisher.IsUnlisted;
using WindowsAppCommunity.CommandLine.Publisher.ForgetMe;
using WindowsAppCommunity.CommandLine.Publisher.Connections;
using WindowsAppCommunity.CommandLine.Publisher.Images;
using WindowsAppCommunity.CommandLine.Publisher.Links;
using WindowsAppCommunity.CommandLine.Publisher.UserRoles;
using WindowsAppCommunity.CommandLine.Publisher.AccentColor;
using WindowsAppCommunity.CommandLine.Publisher.Projects;
using WindowsAppCommunity.CommandLine.Publisher.ChildPublishers;
using WindowsAppCommunity.CommandLine.Publisher.ParentPublishers;

namespace WindowsAppCommunity.CommandLine.Publisher
{
    /// <summary>
    /// Wacsdk publisher commands.
    /// </summary>
    public class WacsdkPublisherCommands : Command
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WacsdkPublisherCommands"/> class.
        /// </summary>
        public WacsdkPublisherCommands(WacsdkCommandConfig config, Option<string> repoOption)
            : base("publisher", "Manage WACSDK publishers.")
        {
            Guard.IsNotNull(config);
            Guard.IsNotNull(repoOption);

            var publisherIdOption = new Option<string>("--publisher-id", "The ID of the publisher.") { Required = true };
            var valueOption = new Option<string>("--value", "The value to set.");
            var boolValueOption = new Option<bool>("--value", "The boolean value to set.");
            var nullableBoolValueOption = new Option<bool?>("--value", "The nullable boolean value to set.");
            var connectionIdOption = new Option<string>("--connection-id", "The ID of the connection.");
            var connectionValueOption = new Option<string>("--connection-value", "The value of the connection.");
            var imagePathOption = new Option<string>("--image-path", "The path to the image file.") { Required = true };
            var imageNameOption = new Option<string?>("--image-name", "Optional custom name for the image. If not provided, the id of the given image will be used.");
            var requiredImageIdOption = new Option<string>("--image-id", "The ID of the image to remove.") { Required = true };
            var optionalImageIdOption = new Option<string?>("--image-id", "The ID of the image to add. If not provided, the id of the given image will be used.");
            var linkIdOption = new Option<string>("--link-id", "The ID of the link.") { Required = true };
            var nameOption = new Option<string>("--name", "The name of the link.") { Required = true };
            var urlOption = new Option<string>("--url", "The URL of the link.");
            var descriptionOption = new Option<string>("--description", "The description of the entity.");
            var userIdOption = new Option<string>("--user-id", "The ID of the user.") { Required = true };
            var roleIdOption = new Option<string>("--role-id", "The ID of the role.") { Required = true };
            var roleNameOption = new Option<string>("--role-name", "The name of the role.") { Required = true };
            var roleDescriptionOption = new Option<string>("--role-description", "The description of the role.");
            var colorOption = new Option<string>("--color", "The accent color value.");
            var projectIdOption = new Option<string>("--project-id", "The ID of the project.") { Required = true };
            var parentPublisherIdOption = new Option<string>("--parent-publisher-id", "The ID of the parent publisher.") { Required = true };
            var childPublisherIdOption = new Option<string>("--child-publisher-id", "The ID of the child publisher.") { Required = true };

            // Add high-level publisher operations
            this.Subcommands.Add(new WacsdkPublisherGetCommand(config, repoOption));
            this.Subcommands.Add(new WacsdkPublisherCreateCommand(config, repoOption));
            this.Subcommands.Add(new WacsdkPublisherListCommand(config, repoOption));
            this.Subcommands.Add(new WacsdkPublisherDeleteCommand(config, repoOption));

            // Add entity property management commands
            this.Subcommands.Add(new EntityNameCommand(config, repoOption, publisherIdOption, valueOption));
            this.Subcommands.Add(new EntityDescription(config, repoOption, publisherIdOption, valueOption));
            this.Subcommands.Add(new EntityExtendedDescription(config, repoOption, publisherIdOption, valueOption));
            this.Subcommands.Add(new EntityIsUnlistedCommand(config, repoOption, publisherIdOption, boolValueOption));
            this.Subcommands.Add(new EntityForgetMeCommand(config, repoOption, publisherIdOption, nullableBoolValueOption));

            // Add collection management commands
            this.Subcommands.Add(new ConnectionsCommand(config, repoOption, publisherIdOption, connectionIdOption, connectionValueOption));
            this.Subcommands.Add(new EntityImagesCommand(config, repoOption, publisherIdOption, imagePathOption, requiredImageIdOption, optionalImageIdOption, imageNameOption));
            this.Subcommands.Add(new LinksCommand(config, repoOption, publisherIdOption, linkIdOption, nameOption, urlOption, descriptionOption));
            this.Subcommands.Add(new UserRolesCommand(config, repoOption, publisherIdOption, userIdOption, roleIdOption, roleNameOption, roleDescriptionOption));
            this.Subcommands.Add(new AccentColorCommand(config, repoOption, publisherIdOption, colorOption));

            // Add publisher-specific collection commands
            this.Subcommands.Add(new ProjectsCommand(config, repoOption, publisherIdOption, projectIdOption));
            this.Subcommands.Add(new ChildPublishersCommand(config, repoOption, parentPublisherIdOption, childPublisherIdOption, roleIdOption, roleNameOption, roleDescriptionOption));
            this.Subcommands.Add(new ParentPublishersCommand(config, repoOption, childPublisherIdOption, parentPublisherIdOption, roleIdOption, roleNameOption, roleDescriptionOption));
        }
    }
}
