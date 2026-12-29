using System;
using System.Linq;
using PowerKit.Extensions;
using YoutubeExplode.Utils;

namespace YoutubeExplode.Playlists;

/// <summary>
/// Represents a syntactically valid YouTube playlist ID.
/// </summary>
public readonly partial struct PlaylistId(string value)
{
    /// <summary>
    /// Raw ID value.
    /// </summary>
    public string Value { get; } = value;

    /// <inheritdoc />
    public override string ToString() => Value;
}

public partial struct PlaylistId
{
    private static bool IsValid(string playlistId) =>
        // Playlist IDs vary greatly in length, but they are at least 2 characters long
        playlistId.Length >= 2
        && playlistId.All(c => char.IsLetterOrDigit(c) || c is '_' or '-');

    private static string? TryNormalize(string? playlistIdOrUrl)
    {
        if (string.IsNullOrWhiteSpace(playlistIdOrUrl))
            return null;

        // Check if already passed an ID
        // PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H
        if (IsValid(playlistIdOrUrl))
            return playlistIdOrUrl;

        // Try to extract the ID from the URL
        // Regular playlist URL
        // https://www.youtube.com/playlist?list=PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H
        // Video or embed URL with playlist ID
        // https://www.youtube.com/watch?v=b8m9zhNAgKs&list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr
        // https://youtu.be/b8m9zhNAgKs?list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr
        // https://www.youtube.com/embed/b8m9zhNAgKs?list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr
        if (Uri.TryCreate(playlistIdOrUrl, UriKind.Absolute, out var uri))
        {
            // Shortened URL
            if (
                UrlEx.IsShortenedYoutubeHost(uri.Host)
                && UrlEx.TryGetQueryParameterValue(uri.Query, "list") is { } shortenedUrlId
                && IsValid(shortenedUrlId)
            )
            {
                return shortenedUrlId;
            }

            // Full URL
            if (
                UrlEx.IsYoutubeHost(uri.Host)
                && UrlEx.GetPathSegments(uri).FirstOrDefault() is var pathSegment
                && (
                    string.Equals(pathSegment, "playlist", StringComparison.Ordinal)
                    || string.Equals(pathSegment, "watch", StringComparison.Ordinal)
                    || string.Equals(pathSegment, "embed", StringComparison.Ordinal)
                )
                && UrlEx.TryGetQueryParameterValue(uri.Query, "list") is { } id
                && IsValid(id)
            )
            {
                return id;
            }
        }

        return null;
    }

    /// <summary>
    /// Attempts to parse the specified string as a YouTube playlist ID or URL.
    /// Returns <see langword="null" /> in case of failure.
    /// </summary>
    public static PlaylistId? TryParse(string? playlistIdOrUrl) =>
        TryNormalize(playlistIdOrUrl)?.Pipe(id => new PlaylistId(id));

    /// <summary>
    /// Parses the specified string as a YouTube playlist ID or URL.
    /// </summary>
    public static PlaylistId Parse(string playlistIdOrUrl) =>
        TryParse(playlistIdOrUrl)
        ?? throw new ArgumentException($"Invalid YouTube playlist ID or URL: '{playlistIdOrUrl}'.");

    /// <summary>
    /// Converts string to ID.
    /// </summary>
    public static implicit operator PlaylistId(string playlistIdOrUrl) => Parse(playlistIdOrUrl);

    /// <summary>
    /// Converts ID to string.
    /// </summary>
    public static implicit operator string(PlaylistId playlistId) => playlistId.ToString();
}

public partial struct PlaylistId : IEquatable<PlaylistId>
{
    /// <inheritdoc />
    public bool Equals(PlaylistId other) =>
        string.Equals(Value, other.Value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is PlaylistId other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    /// <summary>
    /// Equality check.
    /// </summary>
    public static bool operator ==(PlaylistId left, PlaylistId right) => left.Equals(right);

    /// <inheritdoc cref="operator ==(PlaylistId, PlaylistId)" />
    public static bool operator !=(PlaylistId left, PlaylistId right) => !(left == right);
}
