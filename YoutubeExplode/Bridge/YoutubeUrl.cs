using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using YoutubeExplode.Utils;

namespace YoutubeExplode.Bridge;

internal class YoutubeUrl(Uri uri)
{
    private readonly IReadOnlyList<string> _pathSegments = uri.AbsolutePath.Split(
        ['/'],
        StringSplitOptions.RemoveEmptyEntries
    );

    public bool IsShortened { get; } =
        string.Equals(uri.Host, "youtu.be", StringComparison.Ordinal)
        || string.Equals(uri.Host, "www.youtu.be", StringComparison.Ordinal);

    public string? TryGetPathSegment(int index) =>
        _pathSegments.ElementAtOrDefault(index) is { } segment
            ? WebUtility.UrlDecode(segment)
            : null;

    public string? TryGetQueryParameter(string key) =>
        UrlEx.TryGetQueryParameterValue(uri.Query, key);

    public static YoutubeUrl? TryParse(string url)
    {
        if (
            !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            || !(
                string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal)
                || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            )
        )
        {
            return null;
        }

        var result = new YoutubeUrl(uri);

        var isYouTubeHost =
            // This implicitly checks for YouTube domains
            result.IsShortened
            // Allow subdomains and country-specific domains, such as m.youtube.com or youtube.co.uk
            || uri.Host.StartsWith("youtube.", StringComparison.Ordinal)
            || uri.Host.Contains(".youtube.");

        return isYouTubeHost ? result : null;
    }
}
