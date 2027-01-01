using System.CommandLine;
using WindowsAppCommunity.CommandLine.Blog.PostPage;

namespace WindowsAppCommunity.CommandLine.Blog
{
    /// <summary>
    /// Command aggregator for blog generation scenarios.
    /// Registers Post/Page, Pages, and Site scenario commands.
    /// </summary>
    public class WacsdkBlogCommands : Command
    {
        /// <summary>
        /// Initialize blog commands aggregator.
        /// Registers all blog generation scenario subcommands.
        /// </summary>
        public WacsdkBlogCommands()
            : base("blog", "Blog generation commands")
        {
            // Register Post/Page scenario
            this.Subcommands.Add(new PageCommand());
            
            // Register Pages scenario
            this.Subcommands.Add(new PagesCommand());
            
            // Future: Register Site scenario
            // this.Subcommands.Add(new SiteCommand());
        }
    }
}
