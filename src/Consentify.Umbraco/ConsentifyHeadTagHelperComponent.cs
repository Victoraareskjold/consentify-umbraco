using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Options;

namespace Consentify.Umbraco;

/// <summary>
/// Prints the Consentify script as the first thing inside &lt;head&gt;.
/// </summary>
/// <remarks>
/// First matters. The banner script has to install its consent defaults and
/// its guards before analytics, tag manager and pixel tags run, or those have
/// already loaded and set their cookies by the time the visitor sees a banner.
/// ASP.NET Core runs tag helper components on every &lt;head&gt; element of a
/// Razor view that has the MVC tag helpers switched on, which the default
/// Umbraco <c>_ViewImports.cshtml</c> does, so no template has to be edited.
/// </remarks>
public class ConsentifyHeadTagHelperComponent : TagHelperComponent
{
    private readonly IOptionsMonitor<ConsentifyOptions> _options;

    /// <summary>Creates the component.</summary>
    public ConsentifyHeadTagHelperComponent(IOptionsMonitor<ConsentifyOptions> options) => _options = options;

    /// <summary>The view being rendered, set by ASP.NET Core.</summary>
    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext? ViewContext { get; set; }

    /// <summary>Runs ahead of other components that add to the head.</summary>
    public override int Order => -1000;

    /// <inheritdoc />
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (!string.Equals(context.TagName, "head", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        output.PreContent.AppendHtml(ConsentifyScript.Render(ViewContext?.HttpContext, _options.CurrentValue));
    }
}
