using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Adliance.AspNetCore.Buddy.Bulma.TagHelpers;

/// <summary>
/// Renders <c>&lt;tabs&gt;</c> with child <c>&lt;tab&gt;</c> elements as Bulma boxed tabs (<c>&lt;div class="tabs is-boxed"&gt;</c>) followed by one
/// <c>&lt;div class="tab"&gt;</c> per tab containing its content. Tabs without <see cref="TabTagHelper.Url"/> switch client-side (inline JavaScript,
/// inactive panes get <c>is-hidden</c>); tabs with a URL are normal links. Only <c>&lt;tab&gt;</c> children are allowed.
/// </summary>
/// <example>
/// <code>
/// &lt;tabs&gt;
///     &lt;tab title="General" is-active="true"&gt;...&lt;/tab&gt;
///     &lt;tab title="History" icon-class-name="fas fa-clock"&gt;...&lt;/tab&gt;
///     &lt;tab title="Other page" url="/orders/other" /&gt;
/// &lt;/tabs&gt;
/// </code>
/// </example>
[HtmlTargetElement("tabs")]
[RestrictChildren("tab")]
public class TabsTagHelper : TagHelper
{
    /// <inheritdoc />
    public override void Init(TagHelperContext context)
    {
        context.Items["tabs"] = new List<TabTagHelper>();
        base.Init(context);
    }

    /// <inheritdoc />
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        (await output.GetChildContentAsync()).GetContent(); // do not remove because otherwise the child tag helpers are not executed

        var tabs = (List<TabTagHelper>)context.Items["tabs"];

        var builder = new HtmlContentBuilder();
        builder.AppendHtml("<div class=\"tabs is-boxed\">");
        builder.AppendHtml("<ul>");

        var tabIndex = 0;
        foreach (var tab in tabs)
        {
            builder.AppendHtml($"<li class=\"{(tab.IsActive ? "is-active" : "")}\">");

            var url = tab.Url;
            var onclick = "";
            if (string.IsNullOrWhiteSpace(url))
            {
                url = "#";
                onclick = ""
                + "this.closest('.tabs').querySelector('li.is-active').classList.remove('is-active');"
                + "this.closest('li').classList.add('is-active');"
                + "this.closest('.tabs').parentElement.querySelectorAll('div.tab').forEach(function(e) { e.classList.add('is-hidden'); });"
                + $"this.closest('.tabs').parentElement.querySelector('div.tab:nth-child({(tabIndex + 2)})').classList.remove('is-hidden');"
                + "return false;";
            }

            builder.AppendHtml($"<a href=\"{url}\" onclick=\"{onclick}\">");
            if (!string.IsNullOrWhiteSpace(tab.IconClassName))
            {
                builder.AppendHtml($"<span class=\"icon is-small\"><i class=\"{tab.IconClassName}\"></i></span>");
            }

            builder.AppendHtml("<span>");
            builder.AppendHtml(tab.Title);
            builder.AppendHtml("</span>");
            builder.AppendHtml("</a>");
            builder.AppendHtml("</li>");
            tabIndex++;
        }

        builder.AppendHtml("</ul>");
        builder.AppendHtml("</div>");

        output.Content.SetHtmlContent(builder);
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;

        var postBuilder = new HtmlContentBuilder();

        tabIndex = 0;
        foreach (var tab in tabs)
        {
            postBuilder.AppendHtml($"<div class=\"tab{(tab.IsActive ? "" : " is-hidden")}\">");
            postBuilder.AppendHtml(tab.RenderedContent);
            postBuilder.AppendHtml("</div>");
            tabIndex++;
        }

        output.PostContent.SetHtmlContent(postBuilder);
    }
}

/// <summary>
/// A single tab inside <c>&lt;tabs&gt;</c> (see <see cref="TabsTagHelper"/>). Its child content becomes the tab pane.
/// </summary>
[HtmlTargetElement("tab", ParentTag = "tabs")]
public class TabTagHelper : TagHelper
{
    /// <summary>
    /// Attribute <c>url</c>: if set, the tab is a plain link to this URL (server-side tabs). If empty (default), clicking switches panes client-side.
    /// </summary>
    public string Url { get; set; } = "";

    /// <summary>
    /// Attribute <c>title</c>: the tab label. Inserted as raw HTML (not encoded).
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Attribute <c>is-active</c>: marks the initially active tab (<c>is-active</c> class, pane visible). Exactly one tab should be active;
    /// client-side switching expects an active tab to exist.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Attribute <c>icon-class-name</c>: optional CSS classes of an icon shown before the label, e.g. <c>"fas fa-music"</c>.
    /// </summary>
    public string? IconClassName { get; set; }
    internal string? RenderedContent { get; set; }

    /// <inheritdoc />
    public override void Init(TagHelperContext context)
    {
        ((List<TabTagHelper>)context.Items["tabs"]).Add(this);
        base.Init(context);
    }

    /// <inheritdoc />
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var childContent = (await output.GetChildContentAsync()).GetContent();
        output.Content.SetHtmlContent(childContent);
        RenderedContent = childContent;
    }
}
