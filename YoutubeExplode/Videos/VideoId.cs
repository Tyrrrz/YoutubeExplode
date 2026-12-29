using System;
using System.Linq;
using PowerKit.Extensions;
using YoutubeExplode.Utils;

namespace YoutubeExplode.Videos;

/// <summary>
/// Represents a syntactically valid YouTube video ID.
/// </summary>
public readonly partial struct VideoId(string value)
{
    /// <summary>
    /// Raw ID value.
    /// </summary>
    public string Value { get; } = value;

    /// <inheritdoc />
    public override string ToString() => Value;
}

public partial struct VideoId
{
    private static bool IsValid(string videoId) =>
        videoId.Length == 11 && videoId.All(c => char.IsLetterOrDigit(c) || c is '_' or '-');

    private static string? TryNormalize(string? videoIdOrUrl)
    {
        if (string.IsNullOrWhiteSpace(videoIdOrUrl))
            return null;

        // Check if already passed an ID
        // yIVRs6YSbOM
        if (IsValid(videoIdOrUrl))
            return videoIdOrUrl;

        // Try to extract the ID from the URL
        if (Uri.TryCreate(videoIdOrUrl, UriKind.Absolute, out var uri))
        {
            // Shortened URL
            if (UrlEx.IsShortenedYoutubeHost(uri.Host))
            {
                var id = UrlEx.GetPathSegments(uri) switch
                {
                    // https://youtu.be/watch?v=Fcds0_MrgNU
                    ["watch", ..] => UrlEx.TryGetQueryParameterValue(uri.Query, "v"),
                    // https://youtu.be/yIVRs6YSbOM
                    [var segment, ..] => segment,
                    _ => null,
                };

                if (id is not null && IsValid(id))
                    return id;
            }

            // Full URL
            if (UrlEx.IsYoutubeHost(uri.Host))
            {
                var id = UrlEx.GetPathSegments(uri) switch
                {
                    // Regular video URL
                    // https://www.youtube.com/watch?v=yIVRs6YSbOM
                    ["watch", ..] => UrlEx.TryGetQueryParameterValue(uri.Query, "v"),
                    // Embed, shorts, or live URL
                    // https://www.youtube.com/embed/yIVRs6YSbOM
                    // https://www.youtube.com/shorts/sKL1vjP0tIo
                    // https://www.youtube.com/live/jfKfPfyJRdk
                    ["embed" or "shorts" or "live", var segment, ..] => segment,
                    _ => null,
                };

                if (id is not null && IsValid(id))
                    return id;
            }
        }

        return null;
    }

    /// <summary>
    /// Attempts to parse the specified string as a video ID or URL.
    /// Returns <see langword="null" /> in case of failure.
    /// </summary>
    public static VideoId? TryParse(string? videoIdOrUrl) =>
        TryNormalize(videoIdOrUrl)?.Pipe(id => new VideoId(id));

    /// <summary>
    /// Parses the specified string as a YouTube video ID or URL.
    /// Throws an exception in case of failure.
    /// </summary>
    public static VideoId Parse(string videoIdOrUrl) =>
        TryParse(videoIdOrUrl)
        ?? throw new ArgumentException($"Invalid YouTube video ID or URL: '{videoIdOrUrl}'.");

    /// <summary>
    /// Converts string to ID.
    /// </summary>
    public static implicit operator VideoId(string videoIdOrUrl) => Parse(videoIdOrUrl);

    /// <summary>
    /// Converts ID to string.
    /// </summary>
    public static implicit operator string(VideoId videoId) => videoId.ToString();
}

public partial struct VideoId : IEquatable<VideoId>
{
    /// <inheritdoc />
    public bool Equals(VideoId other) =>
        string.Equals(Value, other.Value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is VideoId other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    /// <summary>
    /// Equality check.
    /// </summary>
    public static bool operator ==(VideoId left, VideoId right) => left.Equals(right);

    /// <inheritdoc cref="operator ==(VideoId, VideoId)" />
    public static bool operator !=(VideoId left, VideoId right) => !(left == right);
}
