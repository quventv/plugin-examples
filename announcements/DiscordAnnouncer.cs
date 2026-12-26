using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Quven.Plugins;

namespace Announcements;

/// <summary>Posts a message in a Discord channel for a new title, and for a finished one where asked.</summary>
/// <param name="http">The client of the plugin.</param>
/// <param name="settings">The settings in force.</param>
public sealed class DiscordAnnouncer(HttpClient http, IPluginSettings<AnnouncementSettings> settings)
    : IPluginEventHandler<TitleAdded>, IPluginEventHandler<TitleWatched>
{
    // The one host the manifest declares.
    private const string Webhooks = "https://discord.com/api/webhooks/";

    /// <inheritdoc/>
    public Task HandleAsync(TitleAdded pluginEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pluginEvent);
        return PostAsync($"Added to the library: {NameOf(pluginEvent.Title)}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task HandleAsync(TitleWatched pluginEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pluginEvent);
        return settings.Current.AnnounceWatched
            ? PostAsync($"Watched to the end: {NameOf(pluginEvent.Title)}", cancellationToken)
            : Task.CompletedTask;
    }

    private async Task PostAsync(string said, CancellationToken cancellationToken)
    {
        if (settings.Current.DiscordWebhook is not { IsAbsoluteUri: true } webhook
            || !webhook.AbsoluteUri.StartsWith(Webhooks, StringComparison.Ordinal))
        {
            return;
        }

        using var answer = await http.PostAsJsonAsync(webhook, new Message(said, new Mentions([])), cancellationToken)
            .ConfigureAwait(false);
        answer.EnsureSuccessStatusCode();
    }

    private static string NameOf(EventTitle title) => title switch
    {
        { Show: { } show, Season: { } season, Episode: { } episode } => $"{show} S{season:00}E{episode:00}, {title.Name}",
        { Year: { } year } => $"{title.Name} ({year})",
        _ => title.Name,
    };

    // No mention is parsed: a title never pings anybody.
    private sealed record Message(
        [property: JsonPropertyName("content")] string Content,
        [property: JsonPropertyName("allowed_mentions")] Mentions AllowedMentions);

    private sealed record Mentions([property: JsonPropertyName("parse")] IReadOnlyList<string> Parse);
}
