using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using PowerKit.Extensions;

namespace YoutubeExplode.Utils;

internal static class UrlEx
{
    // Main and country-specific domains, as listed in https://github.com/v2fly/domain-list-community
    private static readonly string[] YoutubeDomains =
    [
        "youtube.ae",
        "youtube.al",
        "youtube.am",
        "youtube.at",
        "youtube.az",
        "youtube.ba",
        "youtube.be",
        "youtube.bg",
        "youtube.bh",
        "youtube.bo",
        "youtube.by",
        "youtube.ca",
        "youtube.cat",
        "youtube.ch",
        "youtube.cl",
        "youtube.co",
        "youtube.co.ae",
        "youtube.co.at",
        "youtube.co.cr",
        "youtube.co.hu",
        "youtube.co.id",
        "youtube.co.il",
        "youtube.co.in",
        "youtube.co.it",
        "youtube.co.jp",
        "youtube.co.ke",
        "youtube.co.kr",
        "youtube.co.ma",
        "youtube.co.me",
        "youtube.co.ni",
        "youtube.co.nl",
        "youtube.co.nz",
        "youtube.co.rs",
        "youtube.co.th",
        "youtube.co.tz",
        "youtube.co.ug",
        "youtube.co.uk",
        "youtube.co.ve",
        "youtube.co.za",
        "youtube.co.zw",
        "youtube.com",
        "youtube.com.ar",
        "youtube.com.au",
        "youtube.com.az",
        "youtube.com.bd",
        "youtube.com.bh",
        "youtube.com.bo",
        "youtube.com.br",
        "youtube.com.by",
        "youtube.com.co",
        "youtube.com.cy",
        "youtube.com.do",
        "youtube.com.ec",
        "youtube.com.ee",
        "youtube.com.eg",
        "youtube.com.es",
        "youtube.com.gh",
        "youtube.com.gr",
        "youtube.com.gt",
        "youtube.com.hk",
        "youtube.com.hn",
        "youtube.com.hr",
        "youtube.com.jm",
        "youtube.com.jo",
        "youtube.com.kh",
        "youtube.com.kw",
        "youtube.com.lb",
        "youtube.com.lv",
        "youtube.com.ly",
        "youtube.com.mk",
        "youtube.com.mt",
        "youtube.com.mx",
        "youtube.com.my",
        "youtube.com.ng",
        "youtube.com.ni",
        "youtube.com.om",
        "youtube.com.pa",
        "youtube.com.pe",
        "youtube.com.ph",
        "youtube.com.pk",
        "youtube.com.pt",
        "youtube.com.py",
        "youtube.com.qa",
        "youtube.com.ro",
        "youtube.com.sa",
        "youtube.com.sg",
        "youtube.com.sv",
        "youtube.com.tn",
        "youtube.com.tr",
        "youtube.com.tw",
        "youtube.com.ua",
        "youtube.com.uy",
        "youtube.com.ve",
        "youtube.cr",
        "youtube.cz",
        "youtube.de",
        "youtube.dk",
        "youtube.ec",
        "youtube.ee",
        "youtube.es",
        "youtube.fi",
        "youtube.fr",
        "youtube.ge",
        "youtube.gr",
        "youtube.gt",
        "youtube.hk",
        "youtube.hn",
        "youtube.hr",
        "youtube.hu",
        "youtube.id",
        "youtube.ie",
        "youtube.in",
        "youtube.iq",
        "youtube.is",
        "youtube.it",
        "youtube.jo",
        "youtube.jp",
        "youtube.kr",
        "youtube.kz",
        "youtube.la",
        "youtube.li",
        "youtube.lk",
        "youtube.lt",
        "youtube.lu",
        "youtube.lv",
        "youtube.ly",
        "youtube.ma",
        "youtube.md",
        "youtube.me",
        "youtube.mk",
        "youtube.mn",
        "youtube.mx",
        "youtube.my",
        "youtube.ng",
        "youtube.ni",
        "youtube.nl",
        "youtube.no",
        "youtube.pa",
        "youtube.pe",
        "youtube.ph",
        "youtube.pk",
        "youtube.pl",
        "youtube.pr",
        "youtube.pt",
        "youtube.qa",
        "youtube.ro",
        "youtube.rs",
        "youtube.ru",
        "youtube.sa",
        "youtube.se",
        "youtube.sg",
        "youtube.si",
        "youtube.sk",
        "youtube.sn",
        "youtube.sv",
        "youtube.tn",
        "youtube.ua",
        "youtube.ug",
        "youtube.uy",
        "youtube.vn",
    ];

    private static Uri? TryParseUri(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri : null;

    // Includes subdomains, such as m.youtube.com
    public static bool IsYoutubeHost(string url) =>
        TryParseUri(url)?.Host is { } host
        && YoutubeDomains.Any(domain =>
            string.Equals(host, domain, StringComparison.OrdinalIgnoreCase)
            || host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase)
        );

    public static bool IsShortenedYoutubeHost(string url) =>
        TryParseUri(url)?.Host is { } host
        && (
            string.Equals(host, "youtu.be", StringComparison.OrdinalIgnoreCase)
            || string.Equals(host, "www.youtu.be", StringComparison.OrdinalIgnoreCase)
        );

    public static IReadOnlyList<string> GetPathSegments(string url) =>
        TryParseUri(url)
            ?.AbsolutePath.Split(['/'], StringSplitOptions.RemoveEmptyEntries)
            .Select(s => WebUtility.UrlDecode(s))
            .ToArray()
        ?? [];

    private static IEnumerable<KeyValuePair<string, string>> EnumerateQueryParameters(string url)
    {
        // Accepts either a URL or a bare query string
        var urlWithoutFragment = url.SubstringUntil("#");
        var query =
            urlWithoutFragment.Contains('?') ? urlWithoutFragment.SubstringAfter("?")
            : TryParseUri(urlWithoutFragment) is null ? urlWithoutFragment
            : "";

        foreach (var parameter in query.Split('&'))
        {
            var key = WebUtility.UrlDecode(parameter.SubstringUntil("="));
            var value = WebUtility.UrlDecode(parameter.SubstringAfter("="));

            if (string.IsNullOrWhiteSpace(key))
                continue;

            yield return new KeyValuePair<string, string>(key, value);
        }
    }

    public static IReadOnlyDictionary<string, string> GetQueryParameters(string url) =>
        EnumerateQueryParameters(url).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

    private static KeyValuePair<string, string>? TryGetQueryParameter(string url, string key)
    {
        foreach (var parameter in EnumerateQueryParameters(url))
        {
            if (string.Equals(parameter.Key, key, StringComparison.Ordinal))
                return parameter;
        }

        return null;
    }

    public static string? TryGetQueryParameterValue(string url, string key) =>
        TryGetQueryParameter(url, key)?.Value;

    public static bool ContainsQueryParameter(string url, string key) =>
        TryGetQueryParameterValue(url, key) is not null;

    public static string RemoveQueryParameter(string url, string key)
    {
        if (!ContainsQueryParameter(url, key))
            return url;

        var urlBuilder = new UriBuilder(url);
        var queryBuilder = new StringBuilder();

        foreach (var parameter in EnumerateQueryParameters(url))
        {
            if (string.Equals(parameter.Key, key, StringComparison.Ordinal))
                continue;

            queryBuilder.Append(queryBuilder.Length > 0 ? '&' : '?');

            queryBuilder.Append(Uri.EscapeDataString(parameter.Key));
            queryBuilder.Append('=');
            queryBuilder.Append(Uri.EscapeDataString(parameter.Value));
        }

        urlBuilder.Query = queryBuilder.ToString();

        return urlBuilder.ToString();
    }

    public static string SetQueryParameter(string url, string key, string value)
    {
        var urlWithoutParameter = RemoveQueryParameter(url, key);
        var hasOtherParameters = urlWithoutParameter.Contains('?');

        return urlWithoutParameter
            + (hasOtherParameters ? '&' : '?')
            + Uri.EscapeDataString(key)
            + '='
            + Uri.EscapeDataString(value);
    }
}
