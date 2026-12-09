using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Consentify.Umbraco;

/// <summary>
/// Manual placement, for layouts where the script is not added by itself.
/// </summary>
public static class HtmlHelperExtensions
{
    /// <summary>
    /// Prints the Consentify script tag. Call it as the first thing inside
    /// &lt;head&gt;: <c>@Html.ConsentifyScript()</c>. Only needed when the
    /// MVC tag helpers are switched off for the layout; when the script has
    /// already been added to the response this prints nothing.
    /// </summary>
    public static IHtmlContent ConsentifyScript(this IHtmlHelper html)
    {
        var httpContext = html.ViewContext.HttpContext;
        var options = httpContext.RequestServices.GetRequiredService<IOptionsMonitor<ConsentifyOptions>>();
        return Umbraco.ConsentifyScript.Render(httpContext, options.CurrentValue);
    }
}
