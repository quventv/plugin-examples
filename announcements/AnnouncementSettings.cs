namespace Announcements;

/// <summary>What the administrator fills in; each property reads the setting of its name in the manifest.</summary>
public sealed class AnnouncementSettings
{
    /// <summary>Gets or sets the address every event is sent to.</summary>
    /// <value>The address of <c>webhook-url</c>, or <see langword="null"/> until written.</value>
    public Uri? WebhookUrl { get; set; }

    /// <summary>Gets or sets the webhook of the Discord channel.</summary>
    /// <value>The address of <c>discord-webhook</c>, or <see langword="null"/> until written.</value>
    public Uri? DiscordWebhook { get; set; }

    /// <summary>Gets or sets a value indicating whether finished titles are announced on Discord.</summary>
    /// <value>The value of <c>announce-watched</c>; <see langword="false"/> until turned on.</value>
    public bool AnnounceWatched { get; set; }
}
