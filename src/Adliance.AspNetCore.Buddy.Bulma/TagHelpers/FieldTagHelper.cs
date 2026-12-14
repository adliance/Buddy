using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Adliance.AspNetCore.Buddy.Bulma.TagHelpers;

/// <summary>
/// Renders <c>&lt;field asp-for="..."&gt;</c> as a complete Bulma form field: label, control, optional icon/addons, validation message,
/// help and warning text. The control type is picked from the attributes and the model type:
/// <list type="bullet">
/// <item><description><c>items</c> set → <c>&lt;select&gt;</c>, or a list of checkboxes if <c>checkboxes</c> is also set (model should be a collection).</description></item>
/// <item><description><see cref="bool"/>/<see cref="Nullable{Boolean}"/> model without <c>items</c> → single checkbox.</description></item>
/// <item><description><c>password</c> → password input; <c>multi-line</c> → textarea; <c>file-upload</c>/<c>multiple-file-upload</c> → Bulma file input.</description></item>
/// <item><description><see cref="DateTime"/>/<see cref="DateOnly"/> → <c>type="date"</c>; <see cref="TimeOnly"/> → <c>type="time"</c>; <c>number</c> → <c>type="number"</c>.
/// These add a hidden <c>__Invariant</c> field so ASP.NET Core model binding parses the value with the invariant culture.</description></item>
/// <item><description>otherwise → <c>type="text"</c> input (the model type does not influence the input type; use the attributes above).</description></item>
/// </list>
/// The <c>&lt;field&gt;</c> element itself becomes a plain <c>&lt;div&gt;</c>. Child content is inserted inside the control before the generated input,
/// so <c>&lt;field label="..."&gt;custom markup&lt;/field&gt;</c> without <c>asp-for</c> renders just label and custom markup.
/// Texts given in <c>label</c>, <c>help</c>, <c>warning</c>, <c>prepend</c> and <c>append</c> are inserted as raw HTML (not encoded).
/// </summary>
/// <example>
/// <code>
/// &lt;field asp-for="Email" label="E-mail" icon="envelope" placeholder="name@example.com" required /&gt;
/// &lt;field asp-for="Country" label="Country" items="@SelectLists.For&lt;Country&gt;()" /&gt;
/// &lt;field asp-for="Price" label="Price" number step="0.01" min="0" append="EUR" /&gt;
/// </code>
/// </example>
[HtmlTargetElement("field")]
public class FieldTagHelper : TagHelper
{
    private readonly IHtmlGenerator _htmlGenerator;

    // Cf. https://github.com/dotnet/aspnetcore/blob/main/src/Mvc/Mvc.Core/src/ModelBinding/FormValueHelper.cs#L6
    private const string CultureInvariantFieldName = "__Invariant";

    /// <summary>
    /// Creates the tag helper. Instantiated by Razor; <paramref name="htmlGenerator"/> is resolved from DI (registered by MVC).
    /// </summary>
    /// <param name="htmlGenerator">The MVC HTML generator used to render labels, inputs, selects and validation messages.</param>
    public FieldTagHelper(IHtmlGenerator htmlGenerator)
    {
        _htmlGenerator = htmlGenerator;
    }

    /// <summary>
    /// The current view context, set automatically by Razor.
    /// </summary>
    [HtmlAttributeNotBound, ViewContext] public ViewContext ViewContext { get; set; } = null!;
    /// <summary>
    /// Attribute <c>asp-for</c>: the model property to render. Determines name, id, value, label <c>for</c>, validation and the control type.
    /// Without it, only the label, child content, help and warning are rendered.
    /// </summary>
    [HtmlAttributeName("asp-for")] public ModelExpression? For { get; set; } = null!;
    /// <summary>
    /// Attribute <c>label</c>: the label text above the control. For a single checkbox it is shown next to the checkbox instead,
    /// and <see cref="Placeholder"/> is used as the label above it. No label is rendered if empty.
    /// </summary>
    [HtmlAttributeName("label")] public string? Label { get; set; }
    /// <summary>
    /// Attribute <c>append</c>: static addon text (Bulma <c>button is-static</c>) shown after the control, e.g. a unit like <c>"EUR"</c>.
    /// </summary>
    [HtmlAttributeName("append")] public string? Append { get; set; }
    /// <summary>
    /// Attribute <c>prepend</c>: static addon text (Bulma <c>button is-static</c>) shown before the control.
    /// </summary>
    [HtmlAttributeName("prepend")] public string? Prepend { get; set; }
    /// <summary>
    /// Attribute <c>icon</c>: Font Awesome icon shown left of the control. A value starting with <c>fa</c> is used as CSS classes as-is
    /// (e.g. <c>"fas fa-user"</c>); any other value is expanded to the Font Awesome Pro duotone class <c>"fad fa-{icon}"</c>.
    /// </summary>
    [HtmlAttributeName("icon")] public string? Icon { get; set; }
    /// <summary>
    /// Attribute <c>help</c>: help text rendered below the control (<c>&lt;div class="help"&gt;</c>).
    /// </summary>
    [HtmlAttributeName("help")] public string? Help { get; set; }
    /// <summary>
    /// Attribute <c>warning</c>: warning text rendered below the control (<c>help is-warning</c>); also gives the control the <c>is-warning</c> state.
    /// </summary>
    [HtmlAttributeName("warning")] public string? Warning { get; set; }
    /// <summary>
    /// Attribute <c>is-warning</c>: gives the control the <c>is-warning</c> state without a warning text. A model validation error (<c>is-danger</c>) takes precedence.
    /// </summary>
    [HtmlAttributeName("is-warning")] public bool IsWarning { get; set; }
    /// <summary>
    /// Attribute <c>placeholder</c>: placeholder of text-like inputs. For a single checkbox it is the label above the checkbox;
    /// for file uploads it is the text of the "choose file" button.
    /// </summary>
    [HtmlAttributeName("placeholder")] public string? Placeholder { get; set; }
    /// <summary>
    /// Attribute <c>items</c>: options for a select (or checkbox list with <see cref="Checkboxes"/>), e.g. from <see cref="SelectLists"/>.
    /// Requires <see cref="For"/>.
    /// </summary>
    [HtmlAttributeName("items")] public IEnumerable<SelectListItem>? Items { get; set; }
    /// <summary>
    /// Attribute <c>multi-line</c>: renders a <c>&lt;textarea&gt;</c> with <see cref="Rows"/> rows.
    /// </summary>
    [HtmlAttributeName("multi-line")] public bool MultiLine { get; set; }
    /// <summary>
    /// Attribute <c>file-upload</c>: renders a Bulma file input that shows the selected file name. Bind the property to <c>IFormFile</c>.
    /// </summary>
    [HtmlAttributeName("file-upload")] public bool FileUpload { get; set; }
    /// <summary>
    /// Attribute <c>file-upload-accept</c>: value of the <c>accept</c> attribute of the file input, e.g. <c>".pdf,image/*"</c>.
    /// </summary>
    [HtmlAttributeName("file-upload-accept")] public string? FileUploadAcceptFilter { get; set; }
    /// <summary>
    /// Attribute <c>multiple-file-upload</c>: like <see cref="FileUpload"/> but allows selecting multiple files (bind to a collection of <c>IFormFile</c>).
    /// </summary>
    [HtmlAttributeName("multiple-file-upload")] public bool MultipleFileUpload { get; set; }
    /// <summary>
    /// Attribute <c>multiple-file-upload-files-label</c>: word shown after the count when several files are selected (e.g. "3 Files"). Defaults to <c>"Files"</c>.
    /// </summary>
    [HtmlAttributeName("multiple-file-upload-files-label")]
    public string? MultipleFileUploadFilesLabel { get; set; } = "Files";
    /// <summary>
    /// Attribute <c>checkboxes</c>: together with <see cref="Items"/>, renders one checkbox per item instead of a select. All checkboxes use the
    /// property name (not the full prefixed name) as <c>name</c>; items whose value matches an element of the model collection (case-insensitive) are checked.
    /// </summary>
    [HtmlAttributeName("checkboxes")] public bool Checkboxes { get; set; }
    /// <summary>
    /// Attribute <c>rows</c>: number of rows of a <see cref="MultiLine"/> textarea. Defaults to 6.
    /// </summary>
    [HtmlAttributeName("rows")] public int Rows { get; set; } = 6;
    /// <summary>
    /// Attribute <c>password</c>: renders a password input. The current value is never rendered.
    /// </summary>
    [HtmlAttributeName("password")] public bool Password { get; set; }
    /// <summary>
    /// Attribute <c>number</c>: renders <c>type="number"</c> plus a hidden <c>__Invariant</c> field so decimals are parsed with the invariant culture.
    /// </summary>
    [HtmlAttributeName("number")] public bool Number { get; set; }
    /// <summary>
    /// Attribute <c>format</c>: .NET format string for the value of text and number inputs, e.g. <c>"{0:0.00}"</c>.
    /// </summary>
    [HtmlAttributeName("format")] public string? Format { get; set; }
    /// <summary>
    /// Attribute <c>required</c>: adds the HTML <c>required</c> attribute (client-side only; server-side validation comes from the model).
    /// </summary>
    [HtmlAttributeName("required")] public bool Required { get; set; }
    /// <summary>
    /// Attribute <c>step</c>: HTML <c>step</c> attribute, e.g. <c>"0.01"</c> for number inputs.
    /// </summary>
    [HtmlAttributeName("step")] public string? Step { get; set; }
    /// <summary>
    /// Attribute <c>min</c>: HTML <c>min</c> attribute for number, date and time inputs (date format <c>yyyy-MM-dd</c>).
    /// </summary>
    [HtmlAttributeName("min")] public string? Min { get; set; }
    /// <summary>
    /// Attribute <c>max</c>: HTML <c>max</c> attribute for number, date and time inputs (date format <c>yyyy-MM-dd</c>).
    /// </summary>
    [HtmlAttributeName("max")] public string? Max { get; set; }
    /// <summary>
    /// Attribute <c>size</c>: Bulma size of label, control, addons and help (<c>Small</c>, <c>Normal</c>, <c>Medium</c>, <c>Large</c>; e.g. <c>size="Small"</c>).
    /// Defaults to <see cref="Size.Normal"/>. Checkbox controls themselves are not resized.
    /// </summary>
    [HtmlAttributeName("size")] public Size FieldSize { get; set; } = Size.Normal;
    /// <summary>
    /// Attribute <c>readonly</c>: makes text-like inputs read-only. For a single checkbox, toggling is reverted via inline JavaScript.
    /// </summary>
    [HtmlAttributeName("readonly")] public bool Readonly { get; set; }
    /// <summary>
    /// Attribute <c>disabled</c>: disables the input, select or checkbox. Browsers don't post disabled controls (the hidden <c>false</c> field of a checkbox is still posted).
    /// </summary>
    [HtmlAttributeName("disabled")] public bool Disabled { get; set; }

    /// <summary>
    /// Attribute <c>auto-complete</c>: if <see langword="false"/>, text-like inputs get <c>autocomplete="off"</c>. Otherwise no autocomplete attribute is rendered.
    /// </summary>
    [HtmlAttributeName("auto-complete")] public bool? AutoComplete { get; set; }

    private bool IsCheckBox => Items == null && (For?.ModelExplorer.ModelType == typeof(bool) || For?.ModelExplorer.ModelType == typeof(bool?));
    private bool IsDateTime => Items == null && (For?.ModelExplorer.ModelType == typeof(DateTime) || For?.ModelExplorer.ModelType == typeof(DateTime?));
    private bool IsDateOnly => Items == null && (For?.ModelExplorer.ModelType == typeof(DateOnly) || For?.ModelExplorer.ModelType == typeof(DateOnly?));
    private bool IsTimeOnly => Items == null && (For?.ModelExplorer.ModelType == typeof(TimeOnly) || For?.ModelExplorer.ModelType == typeof(TimeOnly?));
    private bool IsSelectList => !IsCheckBoxList && Items != null && For != null;
    private bool IsCheckBoxList => Items != null && For != null && Checkboxes;
    private bool HasIcon => !string.IsNullOrWhiteSpace(Icon);
    private bool HasError => For != null && ViewContext.ModelState.GetValidationState(For.Name) == ModelValidationState.Invalid;
    private bool HasWarning => !string.IsNullOrWhiteSpace(Warning);
    private string SizeClass => FieldSize switch
    {
        Size.Small => " is-small",
        Size.Medium => " is-medium",
        Size.Large => " is-large",
        _ => ""
    };
    private string StateClass => HasError ? " is-danger" : HasWarning || IsWarning ? " is-warning" : "";

    /// <inheritdoc />
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var childContent = (await output.GetChildContentAsync()).GetContent();

        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;

        var builder = new HtmlContentBuilder();

        // ReSharper disable MustUseReturnValue
        AppendLabel(builder);

        builder.AppendHtml($"<div class=\"field{(!string.IsNullOrWhiteSpace(Append + Prepend) ? " has-addons" : "")}\" style=\"margin-bottom:0;\">");
        if (!string.IsNullOrWhiteSpace(Prepend))
        {
            builder.AppendHtml($"<div class=\"control\"><a class=\"button is-static{SizeClass}\">{Prepend}</a></div>");
        }

        builder.AppendHtml($"<div class=\"control is-expanded{(HasIcon ? " has-icons-left" : "")}\">");
        if (!string.IsNullOrWhiteSpace(childContent))
        {
            builder.AppendHtml(childContent);
        }

        AppendSelect(builder);
        AppendCheckbox(builder);
        AppendCheckBoxList(builder);
        AppendTextbox(builder);
        builder.AppendHtml("</div>");
        if (!string.IsNullOrWhiteSpace(Append))
        {
            builder.AppendHtml($"<div class=\"control\"><a class=\"button is-static{SizeClass}\">{Append}</a></div>");
        }

        builder.AppendHtml("</div>");
        AppendValidationSection(builder);
        AppendHelpSection(builder);
        AppendWarningSection(builder);
        // ReSharper restore MustUseReturnValue

        output.Content.SetHtmlContent(builder);
    }

    private void AppendLabel(IHtmlContentBuilder builder)
    {
        var labelText = Label;
        if (IsCheckBox)
        {
            labelText = Placeholder;
        }

        if (string.IsNullOrWhiteSpace(labelText))
        {
            return;
        }

        if (For?.ModelExplorer == null)
        {
            builder.AppendHtml($"<label class=\"label{SizeClass}\">{labelText}</label>");
            return;
        }

        var label = _htmlGenerator.GenerateLabel(ViewContext, For?.ModelExplorer, For?.Name, labelText, new { @class = $"label{SizeClass}" });
        builder.AppendHtml(label);
    }

    private void AppendSelect(IHtmlContentBuilder builder)
    {
        if (!IsSelectList || For?.ModelExplorer == null)
        {
            return;
        }

        var select = _htmlGenerator.GenerateSelect(ViewContext, For?.ModelExplorer, null, For?.Name, Items, false, new { });
        if (Disabled)
        {
            select.Attributes.Add("disabled", "disabled");
        }

        if (Required)
        {
            select.Attributes.Add("required", "required");
        }

        builder.AppendHtml($"<div class=\"select is-fullwidth{SizeClass}{StateClass}\">");
        builder.AppendHtml(select);
        builder.AppendHtml("</div>");
        AppendIcon(builder);
    }

    private void AppendCheckbox(IHtmlContentBuilder builder)
    {
        if (!IsCheckBox || For?.ModelExplorer == null)
        {
            return;
        }

        var checkbox = _htmlGenerator.GenerateCheckBox(ViewContext, For?.ModelExplorer, For?.Name, For?.Model is true, new { });
        if (Readonly)
        {
            checkbox.Attributes.Add("readonly", "readonly");
            checkbox.Attributes.Add("onchange", "this.checked = this.readOnly ? !this.checked : this.checked");
        }
        if (Disabled)
        {
            checkbox.Attributes.Add("disabled", "disabled");
        }

        if (Required)
        {
            checkbox.Attributes.Add("required", "required");
        }

        builder.AppendHtml("<label class=\"checkbox\">");
        builder.AppendHtml(checkbox);
        builder.AppendHtml("&nbsp;&nbsp;");

        if (HasIcon)
        {
            var icon = Icon ?? "";
            if (!icon.StartsWith("fa", StringComparison.OrdinalIgnoreCase))
            {
                icon = $"fad fa-{icon}";
            }

            builder.AppendHtml($"<i class=\"{icon}\"></i>");
            builder.AppendHtml("&nbsp;&nbsp;");
        }

        builder.AppendHtml(Label ?? "");
        builder.AppendHtml("</label>");
    }

    private void AppendIcon(IHtmlContentBuilder builder)
    {
        if (HasIcon)
        {
            var icon = Icon ?? "";
            if (!icon.StartsWith("fa", StringComparison.OrdinalIgnoreCase))
            {
                icon = $"fad fa-{icon}";
            }

            builder.AppendHtml($"<span class=\"icon is-left{SizeClass}{StateClass}\"><i class=\"{icon}\"></i></span>");
        }
    }

    private void AppendCheckBoxList(IHtmlContentBuilder builder)
    {
        if (!IsCheckBoxList || For?.ModelExplorer == null || Items == null)
        {
            return;
        }

        IList<string> selectedItems = new List<string>();
        if (For.Model is IEnumerable e)
        {
            foreach (var l in e)
            {
                selectedItems.Add(l.ToString() ?? "");
            }
        }

        foreach (var item in Items)
        {
            builder.AppendHtml("<label class=\"checkbox\">");
            builder.AppendHtml($"<input type=\"checkbox\" value=\"{item.Value}\" name=\"{For.ModelExplorer.Metadata.Name}\" {(selectedItems.Any(x => x.Equals(item.Value, StringComparison.OrdinalIgnoreCase)) ? "checked" : "")} >");
            builder.AppendHtml("&nbsp;&nbsp;");

            if (HasIcon)
            {
                var icon = Icon ?? "";
                if (!icon.StartsWith("fa", StringComparison.OrdinalIgnoreCase))
                {
                    icon = $"fad fa-{icon}";
                }

                builder.AppendHtml($"<i class=\"{icon}\"></i>");
                builder.AppendHtml("&nbsp;&nbsp;");
            }

            builder.AppendHtml(item.Text ?? "");
            builder.AppendHtml("</label>");
        }
    }

    private void AppendTextbox(IHtmlContentBuilder builder)
    {
        if (IsSelectList || IsCheckBox || IsCheckBoxList || For?.ModelExplorer == null)
        {
            return;
        }

        TagBuilder? control = null;
        TagBuilder? invariantControl = null;

        var attributes = new Dictionary<string, object?>
        {
            { "class", $"input{SizeClass}{StateClass}" },
        };
        if (Step != null)
        {
            attributes["step"] = Step;
        }

        if (Placeholder != null)
        {
            attributes["placeholder"] = Placeholder;
        }

        if (Min != null)
        {
            attributes["min"] = Min;
        }

        if (Max != null)
        {
            attributes["max"] = Max;
        }

        if (Required)
        {
            attributes["required"] = "required";
        }

        if (Readonly)
        {
            attributes["readonly"] = "readonly";
        }

        if (Disabled)
        {
            attributes["disabled"] = "disabled";
        }

        if (AutoComplete == false)
        {
            attributes["autocomplete"] = "off";
        }

        if (Password)
        {
            control = _htmlGenerator.GeneratePassword(ViewContext, For?.ModelExplorer, For?.Name, null, attributes);
        }
        else if (MultiLine)
        {
            attributes["class"] = $"textarea{SizeClass}";
            control = _htmlGenerator.GenerateTextArea(ViewContext, For?.ModelExplorer, For?.Name, Rows, 0, attributes);
        }
        else if (FileUpload || MultipleFileUpload)
        {
            builder.AppendHtml($"<div class=\"file has-name is-fullwidth{SizeClass}\"><label class=\"file-label\">");

            var fileUploadAttributes = new Dictionary<string, object?>
            {
                { "type", "file" },
                { "class", "file-input" },
                { "accept", FileUploadAcceptFilter },
                { "onchange", "if (this.files.length > 0) { this.closest(\"div.file\").querySelector(\"span.file-name\").innerText = this.files[0].name; }"},
            };
            if (MultipleFileUpload)
            {
                fileUploadAttributes["multiple"] = "multiple";
                fileUploadAttributes["onchange"] = $"if (this.files.length > 0) {{ this.closest(\"div.file\").querySelector(\"span.file-name\").innerText = this.files.length > 1 ? `${{this.files.length}} {MultipleFileUploadFilesLabel}` : this.files[0].name; }}";
            }

            builder.AppendHtml(_htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name,
                For?.ModelExplorer.Model, null, fileUploadAttributes));

            builder.AppendHtml($"<span class=\"file-cta\"><span class=\"file-label\">{Placeholder}</span></span>");
            builder.AppendHtml("<span class=\"file-name\"></span></label></div>");
        }
        else if (IsDateTime)
        {
            attributes["type"] = "date";
            control = _htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name, (For?.ModelExplorer.Model as DateTime?)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), null, attributes);
            // Generate an extra hidden field such that this field with be parsed with the invariant culture.
            // Cf. https://github.com/dotnet/aspnetcore/pull/43182
            invariantControl = GenerateInvariantCultureMetadata(ViewContext, For?.Name);
        }
        else if (IsDateOnly)
        {
            attributes["type"] = "date";
            control = _htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name, (For?.ModelExplorer.Model as DateOnly?)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), null, attributes);
            // Generate an extra hidden field such that this field with be parsed with the invariant culture.
            // Cf. https://github.com/dotnet/aspnetcore/pull/43182
            invariantControl = GenerateInvariantCultureMetadata(ViewContext, For?.Name);
        }
        else if (IsTimeOnly)
        {
            attributes["type"] = "time";
            control = _htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name, (For?.ModelExplorer.Model as TimeOnly?)?.ToString("HH:mm", CultureInfo.InvariantCulture), null, attributes);
            // Generate an extra hidden field such that this field with be parsed with the invariant culture.
            // Cf. https://github.com/dotnet/aspnetcore/pull/43182
            invariantControl = GenerateInvariantCultureMetadata(ViewContext, For?.Name);
        }
        else if (Number)
        {
            attributes["type"] = "number";
            control = _htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name, For?.ModelExplorer.Model, Format, attributes);
            // Generate an extra hidden field such that this field with be parsed with the invariant culture.
            // Cf. https://github.com/dotnet/aspnetcore/pull/43182
            invariantControl = GenerateInvariantCultureMetadata(ViewContext, For?.Name);
        }
        else
        {
            control = _htmlGenerator.GenerateTextBox(ViewContext, For?.ModelExplorer, For?.Name, For?.ModelExplorer.Model, Format, attributes);
        }

        if (control != null)
        {
            builder.AppendHtml(control);
            if (invariantControl != null)
            {
                builder.AppendHtml(invariantControl);
            }
        }

        AppendIcon(builder);
    }

    private static TagBuilder? GenerateInvariantCultureMetadata(ViewContext context, string? propertyName)
    {
        if (propertyName == null)
        {
            return null;
        }

        var builder = new TagBuilder("input");
        builder.Attributes.Add("type", "hidden");
        builder.Attributes.Add("name", CultureInvariantFieldName);
        var prefix = context.ViewData.TemplateInfo.HtmlFieldPrefix;
        var value = !string.IsNullOrWhiteSpace(prefix) ? $"{prefix}.{propertyName}" : propertyName;
        builder.Attributes.Add("value", value);
        builder.TagRenderMode = TagRenderMode.SelfClosing;
        return builder;
    }

    private void AppendValidationSection(IHtmlContentBuilder builder)
    {
        if (For == null)
        {
            return;
        }

        var validation = _htmlGenerator.GenerateValidationMessage(ViewContext, For.ModelExplorer, For.Name, null, "div", new { @class = $"help is-danger{SizeClass}" });
        builder.AppendHtml(validation);
    }

    private void AppendHelpSection(IHtmlContentBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(Help))
        {
            return;
        }

        builder.AppendHtml("<div class=\"help\">");
        builder.AppendHtml(Help);
        builder.AppendHtml("</div>");
    }

    private void AppendWarningSection(IHtmlContentBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(Warning))
        {
            return;
        }

        builder.AppendHtml("<div class=\"help is-warning\">");
        builder.AppendHtml(Warning);
        builder.AppendHtml("</div>");
    }

    /// <summary>
    /// Bulma control sizes for <see cref="FieldSize"/>.
    /// </summary>
    public enum Size
    {
        /// <summary>Bulma <c>is-small</c>.</summary>
        Small,

        /// <summary>Default size, no size class.</summary>
        Normal,

        /// <summary>Bulma <c>is-medium</c>.</summary>
        Medium,

        /// <summary>Bulma <c>is-large</c>.</summary>
        Large
    }
}
