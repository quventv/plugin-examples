using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Quven.Plugins;

namespace TvMaze;

/// <summary>Searches TVmaze, which holds series and no films. Its data is licensed CC BY-SA, so each synopsis names the page it
/// comes from.</summary>
/// <param name="http">The client of the plugin.</param>
public sealed partial class TvMazeSource(HttpClient http) : IMetadataSource
{
    // One of the two hosts the manifest declares; the other holds posters.
    private const string Api = "https://api.tvmaze.com/";

    /// <inheritdoc/>
    public async Task<IReadOnlyList<MetadataHit>> SearchAsync(MetadataQuery query, int maxResults, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.Kind is not MetadataWorkKind.Series)
        {
            return [];
        }

        var found = await http.GetFromJsonAsync<List<Found>>($"{Api}search/shows?q={Uri.EscapeDataString(query.Title)}", cancellationToken)
            .ConfigureAwait(false) ?? [];

        // The order of TVmaze is kept within those of the year asked for.
        return
        [
            .. found.Select(static one => one.Show)
                .OrderByDescending(show => query.Year is { } year && show.Premiered?.Year == year)
                .Take(maxResults)
                .Select(static show => new MetadataHit
                {
                    Id = show.Id.ToString(CultureInfo.InvariantCulture),
                    Title = show.Name,
                    Year = show.Premiered?.Year,
                    Overview = Synopsis(show),
                    PosterUrl = show.Image?.Medium,
                    ImdbId = show.Externals?.Imdb,
                    TvdbId = show.Externals?.Thetvdb,
                }),
        ];
    }

    /// <inheritdoc/>
    public async Task<MetadataWork?> ReadAsync(MetadataWorkKind kind, string id, string? culture, CancellationToken cancellationToken)
    {
        if (kind is not MetadataWorkKind.Series || !int.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            return null;
        }

        using var answer = await http.GetAsync(new Uri($"{Api}shows/{number}"), cancellationToken).ConfigureAwait(false);
        if (answer.StatusCode is HttpStatusCode.NotFound)
        {
            return null;
        }

        answer.EnsureSuccessStatusCode();
        if (await answer.Content.ReadFromJsonAsync<Show>(cancellationToken).ConfigureAwait(false) is not { } show)
        {
            return null;
        }

        return new MetadataWork
        {
            Id = id,
            Title = show.Name,
            Year = show.Premiered?.Year,
            ReleaseDate = show.Premiered,
            Overview = Synopsis(show),
            PosterUrl = show.Image?.Original,
            ImdbId = show.Externals?.Imdb,
            TvdbId = show.Externals?.Thetvdb,
            Genres = show.Genres ?? [],
            RuntimeMinutes = show.AverageRuntime,
            Rating = show.Rating?.Average,
        };
    }

    // CC BY-SA: a synopsis is never shown without its source.
    private static string? Synopsis(Show show) =>
        PlainText(show.Summary) is { } summary ? $"{summary}\n\nTVmaze, CC BY-SA: {show.Url}" : null;

    // The summaries of TVmaze are HTML; a paragraph ends its line.
    private static string? PlainText(string? html) =>
        html is null || WebUtility.HtmlDecode(Tag.Replace(LineEnd.Replace(html, "\n"), string.Empty)).Trim() is not { Length: > 0 } text
            ? null
            : text;

    [GeneratedRegex(@"</p>\s*|<br\s*/?>", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, 1000)]
    private static partial Regex LineEnd { get; }

    [GeneratedRegex("<[^<>]*>", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Tag { get; }

    private sealed record Found(Show Show);

    private sealed record Show(
        int Id, string Url, string Name, DateOnly? Premiered, int? AverageRuntime, string? Summary, List<string>? Genres, Picture? Image,
        Identifiers? Externals, Score? Rating);

    private sealed record Picture(string? Medium, string? Original);

    private sealed record Identifiers(string? Imdb, int? Thetvdb);

    private sealed record Score(double? Average);
}
