using Microsoft.Extensions.Logging;
using Quven.Plugins;

namespace MyPlugin;

/// <summary>The plugin: it writes a line for each title that enters a library.</summary>
public sealed class Plugin : QuvenPlugin
{
    /// <inheritdoc/>
    public override void Configure(IPluginBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.On(new TitleLog(builder.Context.Loggers.CreateLogger<TitleLog>()));
    }
}

/// <summary>Writes the titles that enter the libraries.</summary>
/// <param name="logger">The logger, whose lines stay on the server.</param>
public sealed partial class TitleLog(ILogger<TitleLog> logger) : IPluginEventHandler<TitleAdded>
{
    /// <inheritdoc/>
    public Task HandleAsync(TitleAdded pluginEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pluginEvent);
        Added(logger, pluginEvent.Title.Name);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Added to the library: {Title}.")]
    private static partial void Added(ILogger logger, string title);
}
