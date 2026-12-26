using System.Net.Http.Json;
using Quven.Plugins;

namespace Announcements;

/// <summary>Sends every event, as JSON, to the address the administrator wrote.</summary>
/// <param name="http">The client of the plugin.</param>
/// <param name="settings">The settings in force.</param>
public sealed class WebhookForwarder(HttpClient http, IPluginSettings<AnnouncementSettings> settings) : IPluginEventHandler<PluginEvent>
{
    /// <inheritdoc/>
    public async Task HandleAsync(PluginEvent pluginEvent, CancellationToken cancellationToken)
    {
        if (settings.Current.WebhookUrl is not { IsAbsoluteUri: true } address)
        {
            return;
        }

        // Serialized as the base type, so the body names its kind.
        using var answer = await http.PostAsJsonAsync(address, pluginEvent, cancellationToken).ConfigureAwait(false);
        answer.EnsureSuccessStatusCode();
    }
}
