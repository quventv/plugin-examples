using Quven.Plugins;

namespace TvMaze;

/// <summary>Offers the series of TVmaze where an administrator matches a title by hand.</summary>
public sealed class TvMazePlugin : QuvenPlugin
{
    /// <inheritdoc/>
    public override void Configure(IPluginBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.AddMetadataSource(new TvMazeSource(builder.Context.Http));
    }
}
