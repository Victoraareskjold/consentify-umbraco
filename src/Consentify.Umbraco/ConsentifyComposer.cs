using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Consentify.Umbraco;

/// <summary>
/// Found by Umbraco at startup, so installing the NuGet package is the whole
/// registration. Nothing has to be added to Program.cs.
/// </summary>
public class ConsentifyComposer : IComposer
{
    /// <inheritdoc />
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services
            .AddOptions<ConsentifyOptions>()
            .Bind(builder.Config.GetSection(ConsentifyOptions.SectionName));

        builder.Services.AddTransient<ITagHelperComponent, ConsentifyHeadTagHelperComponent>();
    }
}
