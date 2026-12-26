using System.Net.Http.Json;
using Quven.Plugins;

namespace SubtitleLibrary;

/// <summary>Reads <c>index.json</c>, a list of files and what each is made for, and offers those of the title asked for.</summary>
/// <param name="http">The client of the plugin.</param>
/// <param name="settings">The settings in force.</param>
public sealed class LibrarySource(HttpClient http, IPluginSettings<LibrarySettings> settings) : ISubtitleSource
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<SubtitleHit>> SearchAsync(SubtitleQuery query, int maxResults, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (Folder() is not { } folder)
        {
            return [];
        }

        var files = await IndexAsync(folder, cancellationToken).ConfigureAwait(false);
        return
        [
            .. files.Where(file => IsFor(file, query)).Take(maxResults).Select(static file => new SubtitleHit
            {
                Id = file.File,
                Language = file.Language,
                Format = Path.GetExtension(file.File).TrimStart('.'),
                Season = file.Season,
                Episode = file.Episode,
                ImdbId = file.ImdbId,
                ReleaseName = Path.GetFileNameWithoutExtension(file.File),
            }),
        ];
    }

    /// <inheritdoc/>
    public async Task<SubtitleFile> FetchAsync(string id, string language, CancellationToken cancellationToken)
    {
        var folder = Folder() ?? throw new InvalidOperationException("The address of the library is not written.");

        // Only a file the index names: an id is never a path of its own.
        var files = await IndexAsync(folder, cancellationToken).ConfigureAwait(false);
        var file = files.FirstOrDefault(entry => entry.File == id)
            ?? throw new InvalidOperationException("The library no longer holds the file.");
        var content = await http.GetByteArrayAsync(new Uri(folder, Uri.EscapeDataString(file.File)), cancellationToken).ConfigureAwait(false);
        return new SubtitleFile(content, Path.GetExtension(file.File).TrimStart('.'));
    }

    // An episode is found by the series, its season and its number.
    private static bool IsFor(IndexedFile file, SubtitleQuery query) =>
        file.Language.Equals(query.Language, StringComparison.OrdinalIgnoreCase)
        && file.Season == query.Season
        && file.Episode == query.Episode
        && file.ImdbId is { Length: > 0 } wanted
        && wanted == (query.Kind is SubtitleWorkKind.Episode ? query.ShowImdbId : query.ImdbId);

    private Uri? Folder() =>
        settings.Current.LibraryUrl is { IsAbsoluteUri: true } address
            ? new Uri(address.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/")
            : null;

    // Passed over: no language, or no file of its own.
    private async Task<List<IndexedFile>> IndexAsync(Uri folder, CancellationToken cancellationToken)
    {
        var index = await http.GetFromJsonAsync<List<IndexedFile>>(new Uri(folder, "index.json"), cancellationToken).ConfigureAwait(false);
        return
        [
            .. (index ?? []).Where(static file => file is { File: { Length: > 0 } and not ("." or ".."), Language: not null }),
        ];
    }

    private sealed record IndexedFile(string File, string Language, string? ImdbId, int? Season, int? Episode);
}
