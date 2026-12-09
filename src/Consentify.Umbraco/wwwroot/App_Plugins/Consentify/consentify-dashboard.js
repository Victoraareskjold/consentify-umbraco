import { html, css } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";

/**
 * Settings > Consentify. Explains where the token goes and links to the
 * Consentify dashboard. It reads and stores nothing: the token lives in
 * appsettings.json, so it follows the site through its environments like
 * every other setting.
 */
export default class ConsentifyDashboardElement extends UmbLitElement {
  static styles = css`
    :host {
      display: block;
      padding: var(--uui-size-layout-1);
    }
    uui-box {
      max-width: 760px;
      margin-bottom: var(--uui-size-layout-1);
    }
    p {
      margin: 0 0 var(--uui-size-space-4);
      line-height: 1.5;
    }
    ol {
      margin: 0 0 var(--uui-size-space-4);
      padding-left: var(--uui-size-space-5);
      line-height: 1.7;
    }
    pre {
      margin: 0 0 var(--uui-size-space-4);
      padding: var(--uui-size-space-4);
      border-radius: var(--uui-border-radius);
      background: var(--uui-color-surface-alt);
      font-size: 13px;
      overflow-x: auto;
    }
    a {
      color: var(--uui-color-interactive);
    }
  `;

  render() {
    return html`
      <uui-box headline="Consentify cookie banner">
        <p>
          Consentify shows the cookie banner on this site and holds analytics
          and marketing tags back until the visitor has consented. The banner
          is designed and managed in the Consentify dashboard.
        </p>
        <uui-button
          look="primary"
          label="Open the Consentify dashboard"
          href="https://www.consentify.app/dashboard?platform=umbraco"
          target="_blank"
          rel="noopener"
        ></uui-button>
      </uui-box>

      <uui-box headline="Setup">
        <ol>
          <li>
            Create a free account at
            <a href="https://www.consentify.app" target="_blank" rel="noopener">consentify.app</a>
            and add this site's domain.
          </li>
          <li>Copy the domain's public token from the dashboard.</li>
          <li>Add it to <code>appsettings.json</code> and restart the site:</li>
        </ol>
        <pre><code>${`"Consentify": {
  "PublicToken": "your-public-token"
}`}</code></pre>
        <p>
          The script is then printed first in the
          <code>&lt;head&gt;</code> of every page. Remove analytics and
          marketing tags you switch on in Consentify from your own templates,
          otherwise they load twice and before consent.
        </p>
        <p>
          Several sites in one installation? Give each hostname its own token:
        </p>
        <pre><code>${`"Consentify": {
  "Domains": {
    "example.com": "token-for-example-com",
    "example.no": "token-for-example-no"
  }
}`}</code></pre>
        <p>
          <a href="https://www.consentify.app/docs" target="_blank" rel="noopener">Documentation</a>
          ·
          <a href="https://www.consentify.app/privacy" target="_blank" rel="noopener">Privacy</a>
          ·
          <a href="https://www.consentify.app/tos" target="_blank" rel="noopener">Terms</a>
        </p>
      </uui-box>
    `;
  }
}

customElements.define("consentify-dashboard", ConsentifyDashboardElement);
