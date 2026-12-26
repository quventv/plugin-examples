using Microsoft.Extensions.Logging;
using Quven.Plugins;

namespace Announcements;

/// <summary>Tells a webhook what happens on the server, and a Discord channel what is new.</summary>
public sealed class AnnouncementsPlugin : QuvenPlugin
{
    /// <inheritdoc/>
    public override void Configure(IPluginBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var settings = builder.Context.Settings<AnnouncementSettings>();
        builder.On(new WebhookForwarder(builder.Context.Http, settings));
        var announcer = new DiscordAnnouncer(
            builder.Context.Http, settings, builder.Context.Loggers.CreateLogger<DiscordAnnouncer>());
        builder.On<TitleAdded>(announcer);
        builder.On<TitleWatched>(announcer);
    }
}
