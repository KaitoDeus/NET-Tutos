using Microsoft.AspNetCore.Razor.TagHelpers;

namespace NET_Tutos.TagHelpers;

/// <summary>
/// Automatically attaches the per-request CSP nonce to inline &lt;script&gt; tags
/// so nonce-based Content-Security-Policy enforcement works across all Razor views
/// without requiring 'unsafe-inline' in script-src.
/// </summary>
[HtmlTargetElement("script")]
public sealed class CspNonceTagHelper : TagHelper
{
    public const string HttpContextItemKey = "CspNonce";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CspNonceTagHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // External scripts are authorized by origin/hash and do not require nonces,
        // and non-executable JSON-LD blocks are skipped cleanly.
        if (output.Attributes.ContainsName("nonce") || output.Attributes.ContainsName("src"))
        {
            return;
        }

        var typeAttr = output.Attributes["type"]?.Value?.ToString();
        if (string.Equals(typeAttr, "application/ld+json", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var nonce = _httpContextAccessor.HttpContext?.Items[HttpContextItemKey] as string;
        if (!string.IsNullOrEmpty(nonce))
        {
            output.Attributes.SetAttribute("nonce", nonce);
        }
    }
}
