# Consentify for Umbraco

Adds the [Consentify](https://www.consentify.app) cookie consent banner to an Umbraco site.

Install the package, add your public token to `appsettings.json`, and the Consentify script is printed as the first thing in the `<head>` of every page. No template has to be edited.

## What Consentify does

- Shows a cookie banner you design in the Consentify dashboard, in the visitor's language.
- Holds analytics and marketing tags (Google Analytics, Google Tag Manager, Meta Pixel and others) back until the visitor has consented.
- Keeps a consent log with timestamp and policy version.
- Lets an agency manage every client site from one dashboard.

Consentify has a free plan. See [consentify.app](https://www.consentify.app) for plans and prices.

## Requirements

Umbraco 17 (LTS) or 18, on .NET 10.

## Install

```bash
dotnet add package Consentify.Umbraco
```

## Setup

1. Create an account at [consentify.app](https://www.consentify.app) and add your domain.
2. Copy the domain's public token from the [Consentify dashboard](https://www.consentify.app/dashboard?platform=umbraco).
3. Add it to `appsettings.json`:

```json
{
  "Consentify": {
    "PublicToken": "your-public-token"
  }
}
```

4. Restart the site. Open a page and check that the banner shows.

The package also adds a **Consentify** dashboard to the Settings section of the backoffice, with these steps and a link to the Consentify dashboard.

### Remove the tags Consentify now loads

Every analytics or marketing tool you switch on in Consentify has to be removed from your own templates. Otherwise it loads twice, and the copy in your template loads before consent.

### Several sites in one installation

A token in Consentify belongs to one domain. When one Umbraco installation serves several sites, give each hostname its own token:

```json
{
  "Consentify": {
    "Domains": {
      "example.com": "token-for-example-com",
      "example.no": "token-for-example-no"
    }
  }
}
```

`www.` is ignored when matching. A hostname with no entry falls back to `PublicToken`, and gets no script if that is empty too.

### Settings

| Setting | Default | What it does |
| --- | --- | --- |
| `Consentify:PublicToken` | empty | The token used for every hostname without its own entry in `Domains`. |
| `Consentify:Domains` | empty | Hostname to token, for multi-site installations. |
| `Consentify:Enabled` | `true` | Set to `false` to stop printing the script, for example in `appsettings.Development.json`. |

## How the script is added

The package registers an ASP.NET Core tag helper component that runs on the `<head>` element of your Razor views and puts this tag first inside it:

```html
<script async src="https://www.consentify.app/api/gateway?token=your-public-token"></script>
```

It has to come first. The script must set its consent defaults before analytics and marketing tags run, or they have already set their cookies by the time the visitor sees the banner.

The script is never added to the backoffice (`/umbraco`).

### If the banner does not show

The tag helper component needs the MVC tag helpers, which the default Umbraco `Views/_ViewImports.cshtml` switches on with this line:

```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

If your project has removed that line, either put it back or print the tag yourself as the first thing inside `<head>` in your layout:

```cshtml
@using Consentify.Umbraco
<head>
    @Html.ConsentifyScript()
    ...
</head>
```

Headless sites, where another application renders the pages, do not use Razor views. Add the script tag from the Consentify dashboard to that application instead.

### Let visitors change their mind

Add a button or link with the id `revoke-consent-btn` anywhere in your templates, and Consentify opens the banner again when it is clicked.

## External service

The package makes the visitor's browser load a script from `https://www.consentify.app/api/gateway?token=YOUR_TOKEN`. The public token identifies your domain. The package itself sends nothing from your server. The Consentify script records consent decisions as described in the [privacy policy](https://www.consentify.app/privacy).

- [Terms of Service](https://www.consentify.app/tos)
- [Privacy Policy](https://www.consentify.app/privacy)
- [Data Processing Agreement](https://www.consentify.app/dpa)

## Development

```bash
dotnet build src/Consentify.Umbraco
dotnet pack src/Consentify.Umbraco -c Release -o artifacts
```

The version lives in two places that must match: `<Version>` in `src/Consentify.Umbraco/Consentify.Umbraco.csproj` and `"version"` in `src/Consentify.Umbraco/wwwroot/App_Plugins/Consentify/umbraco-package.json`.

## License

MIT
