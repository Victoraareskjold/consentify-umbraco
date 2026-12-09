using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;

namespace Consentify.Umbraco;

/// <summary>
/// Decides whether a request gets the Consentify script, and builds the tag.
/// </summary>
public static class ConsentifyScript
{
    private const string GatewayUrl = "https://www.consentify.app/api/gateway";
    private const string RenderedKey = "Consentify.Umbraco.Rendered";

    /// <summary>
    /// Returns the script tag for this request, or an empty result when there
    /// is nothing to print: the package is switched off, the request is for
    /// the backoffice, no token matches the hostname, or the tag was already
    /// printed earlier in the same response.
    /// </summary>
    public static IHtmlContent Render(HttpContext? httpContext, ConsentifyOptions options)
    {
        if (httpContext is null || !options.Enabled)
        {
            return HtmlString.Empty;
        }

        if (httpContext.Items.ContainsKey(RenderedKey) || IsBackOffice(httpContext.Request))
        {
            return HtmlString.Empty;
        }

        var token = ResolveToken(httpContext.Request.Host.Host, options);
        if (token is null)
        {
            return HtmlString.Empty;
        }

        httpContext.Items[RenderedKey] = true;

        // The same tag the Consentify dashboard hands out, so an Umbraco site
        // behaves like a hand-installed one. Uri.EscapeDataString leaves only
        // unreserved characters, so the value is safe inside the attribute.
        var src = $"{GatewayUrl}?token={Uri.EscapeDataString(token)}";
        return new HtmlString($"<script async src=\"{src}\"></script>\n");
    }

    /// <summary>
    /// The token for a hostname: its own entry in <c>Domains</c> first (with
    /// or without "www."), then the shared <c>PublicToken</c>.
    /// </summary>
    public static string? ResolveToken(string? host, ConsentifyOptions options)
    {
        if (!string.IsNullOrWhiteSpace(host) && options.Domains.Count > 0)
        {
            var bare = StripWww(host.Trim());
            foreach (var (domain, domainToken) in options.Domains)
            {
                if (string.Equals(StripWww(domain.Trim()), bare, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(domainToken))
                {
                    return domainToken.Trim();
                }
            }
        }

        return string.IsNullOrWhiteSpace(options.PublicToken) ? null : options.PublicToken.Trim();
    }

    private static string StripWww(string host) =>
        host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host[4..] : host;

    // The backoffice has lived at /umbraco since Umbraco 13 and the path can
    // no longer be changed. Editors must never get a cookie banner there.
    private static bool IsBackOffice(HttpRequest request) =>
        request.Path.StartsWithSegments("/umbraco", StringComparison.OrdinalIgnoreCase);
}
