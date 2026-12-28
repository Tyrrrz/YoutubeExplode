using System;
using System.Linq;
using System.Net;

namespace YoutubeExplode.Utils;

internal class YouTubeUrl(Uri uri)
{
    private readonly string[] _segments = uri.AbsolutePath.Trim('/').Split('/');

    public bool IsShortened { get; } = uri.Host is "youtu.be" or "www.youtu.be";

    public string? TryGetPathSegment(int index) =>
        _segments.ElementAtOrDefault(index) is { } segment ? WebUtility.UrlDecode(segment) : null;

    public string? TryGetQueryParameter(string key) =>
        UrlEx.TryGetQueryParameterValue(uri.Query, key);

    public static YouTubeUrl? TryParse(string url)
    {
        url = url.Trim();

        // Scheme is optional in user input
        var absoluteUrl =
            url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                ? url
                : "https://" + url;

        if (!Uri.TryCreate(absoluteUrl, UriKind.Absolute, out var uri))
            return null;

        var result = new YouTubeUrl(uri);

        // Allow subdomains and country-specific domains, such as m.youtube.com or youtube.co.uk
        var isYouTubeHost =
            result.IsShortened
            || uri.Host.StartsWith("youtube.", StringComparison.Ordinal)
            || uri.Host.Contains(".youtube.");

        return isYouTubeHost ? result : null;
    }
}
