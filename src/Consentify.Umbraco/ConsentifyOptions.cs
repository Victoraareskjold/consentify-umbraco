namespace Consentify.Umbraco;

/// <summary>
/// Settings read from the <c>Consentify</c> section of appsettings.json.
/// </summary>
public class ConsentifyOptions
{
    /// <summary>The configuration section the options are bound to.</summary>
    public const string SectionName = "Consentify";

    /// <summary>
    /// Set to <c>false</c> to stop printing the script without removing the
    /// token, for example in a local or staging environment.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// The public token of the domain in the Consentify dashboard. Used for
    /// every hostname that has no entry of its own in <see cref="Domains"/>.
    /// </summary>
    public string? PublicToken { get; set; }

    /// <summary>
    /// Hostname to public token, for an Umbraco installation that serves
    /// several sites. A token in Consentify belongs to one domain, so each
    /// site needs its own. "www." is ignored when matching.
    /// </summary>
    public Dictionary<string, string> Domains { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
