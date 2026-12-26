using Quven.Plugins;

namespace SubtitleLibrary;

/// <summary>Offers the subtitles an administrator keeps on a web server of theirs.</summary>
public sealed class SubtitleLibraryPlugin : QuvenPlugin
{
    /// <inheritdoc/>
    public override void Configure(IPluginBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.AddSubtitleSource(new LibrarySource(builder.Context.Http, builder.Context.Settings<LibrarySettings>()));
    }
}

/// <summary>What the administrator fills in.</summary>
public sealed class LibrarySettings
{
    /// <summary>Gets or sets the folder that holds <c>index.json</c> and the files it names.</summary>
    /// <value>The address of <c>library-url</c>, or <see langword="null"/> until written.</value>
    public Uri? LibraryUrl { get; set; }
}
