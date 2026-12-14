using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Adliance.AspNetCore.Buddy.Bulma.TagHelpers;

/// <summary>
/// Renders <c>&lt;card&gt;</c> as a Bulma card: <c>&lt;div class="card"&gt;</c> with an optional <c>card-header</c> and the child content
/// in <c>&lt;div class="card-content"&gt;</c>. Other attributes (e.g. <c>class</c>, <c>id</c>) are kept; <c>card</c> is added to existing classes.
/// </summary>
/// <example>
/// <code>
/// &lt;card title="Details" collapsible-start-open="true" class="mb-4"&gt;
///     Content
/// &lt;/card&gt;
/// </code>
/// </example>
[HtmlTargetElement("card")]
public class CardTagHelper : TagHelper
{
    /// <summary>
    /// Attribute <c>title</c>: text shown in the <c>card-header-title</c>. Inserted as raw HTML (not encoded).
    /// If neither this nor <see cref="CollapsibleStartOpen"/> is set, no header is rendered.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Attribute <c>collapsible-icon-class-name</c>: CSS classes of the toggle icon in the header of a collapsible card.
    /// Defaults to <c>"far fa-angle-down"</c> (Font Awesome).
    /// </summary>
    public string CollapsibleIconClassName { get; set; } = "far fa-angle-down";

    /// <summary>
    /// Attribute <c>collapsible-start-open</c>: if set, the card gets a header button that toggles the content (client-side, inline JavaScript).
    /// <see langword="true"/> renders it expanded, <see langword="false"/> collapsed (<c>is-hidden</c>). If not set, the card is not collapsible.
    /// </summary>
    public bool? CollapsibleStartOpen { get; set; }

    /// <inheritdoc />

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var childContent = (await output.GetChildContentAsync()).GetContent();

        var builder = new HtmlContentBuilder();

        if (!string.IsNullOrWhiteSpace(Title) || CollapsibleStartOpen.HasValue)
        {
            builder.AppendHtml($""""
                <header class="card-header">
                <p class="card-header-title">
                {Title}
                </p>
                """");

            if (CollapsibleStartOpen.HasValue)
            {
                builder.AppendHtml($""""
                <button class="card-header-icon" onclick="this.closest('.card').querySelector('.card-content').classList.toggle('is-hidden'); const icon=this.closest('.card').querySelector('.icon i'); icon.style.transform = icon.style.transform ? '' : 'scaleY(-1)';">
                <span class="icon">
                <i class="{CollapsibleIconClassName}" style="{(CollapsibleStartOpen == false ? "transform:scaleY(-1)" : "")}"></i>
                </span>
                </button>
                """");
            }

            builder.AppendHtml(""""
                </header>
                """");
        }

        builder.AppendHtml($""""
            <div class="card-content{(CollapsibleStartOpen == false ? " is-hidden" : "")}">
            """");
        builder.AppendHtml(childContent);
        builder.AppendHtml(""""
            </div>
            """");

        output.Content.SetHtmlContent(builder);
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.AddClass("card", HtmlEncoder.Default);
    }
}
