# Adliance.AspNetCore.Buddy.Bulma

Razor tag helpers that render [Bulma](https://bulma.io) markup for ASP.NET Core MVC and Razor Pages:
`<field>` (label, input/select/checkbox/textarea/file upload, icon, addons, validation and help in one tag), `<card>`
(optionally collapsible) and `<tabs>`/`<tab>`, plus `SelectLists` helpers to build `SelectListItem` lists from enums,
dictionaries and strings. The package ships no CSS or JavaScript: include Bulma (and Font Awesome for icons) yourself.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Bulma
```

Target framework: `net8.0`. Depends on: `Microsoft.AspNetCore.App` (framework reference), `Adliance.AspNetCore.Buddy`
(for `GetDisplayName()`).

## Setup

Register the tag helpers in `Views/_ViewImports.cshtml` or `Pages/_ViewImports.cshtml`:

```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, Adliance.AspNetCore.Buddy.Bulma
@using Adliance.AspNetCore.Buddy.Bulma
```

`<field>` needs MVC's `IHtmlGenerator`, which `AddControllersWithViews()` / `AddRazorPages()` already register.
No other DI registration or configuration is needed. Reference the CSS in your layout, for example:

```html
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bulma@1.0.2/css/bulma.min.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css">
```

## Usage

### `<field>`

```cshtml
<form method="post">
    <field asp-for="Name" label="Name" icon="fas fa-user" placeholder="Jane Doe" required />
    <field asp-for="Password" label="Password" password auto-complete="false" />
    <field asp-for="Price" label="Price" number step="0.01" min="0" append="EUR" />
    <field asp-for="BirthDate" label="Birth date" min="1900-01-01" />          @* DateTime/DateOnly -> type="date" *@
    <field asp-for="StartTime" label="Start" />                                @* TimeOnly -> type="time" *@
    <field asp-for="Notes" label="Notes" multi-line rows="3" help="Optional" />
    <field asp-for="Country" label="Country" items="@SelectLists.For<Country>()" />
    <field asp-for="Tags" label="Tags" items="@SelectLists.For(allTags)" checkboxes />
    <field asp-for="AcceptTerms" placeholder="Terms" label="I accept the terms" />  @* bool -> checkbox *@
    <field asp-for="Attachment" label="File" placeholder="Choose a file..." file-upload file-upload-accept=".pdf" />
    <field asp-for="Email" label="E-mail" size="Small" warning="Will be visible to others" />
</form>
```

For a simple text field like

```cshtml
<field asp-for="Name" label="Name" icon="user" placeholder="Jane Doe" required />
```

the generated HTML is roughly as follows (formatted; real output is on one line, and model validation adds `data-val-*` attributes):

```html
<div>
  <label class="label" for="Name">Name</label>
  <div class="field" style="margin-bottom:0;">
    <div class="control is-expanded has-icons-left">
      <input class="input" placeholder="Jane Doe" required="required" type="text" id="Name" name="Name" value="" />
      <span class="icon is-left"><i class="fad fa-user"></i></span>
    </div>
  </div>
  <div class="help is-danger field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></div>
</div>
```

With `prepend`/`append` the inner `div.field` gets `has-addons` and `<div class="control"><a class="button is-static">...</a></div>`
around the control. With a model error, the control and icon get `is-danger`. `warning="..."`/`is-warning` give `is-warning`
and render `<div class="help is-warning">`. `help="..."` renders `<div class="help">`.

Attributes of `<field>`:

| Attribute | Type | Default | Effect |
|---|---|---|---|
| `asp-for` | model expression | – | Property to render; determines name/id/value/validation and control type. |
| `label` | string | – | Label above the control (next to the box for single checkboxes). |
| `placeholder` | string | – | Input placeholder; label above a single checkbox; button text of file uploads. |
| `help` / `warning` | string | – | Help text / warning text below the control. |
| `is-warning` | bool | `false` | Warning state without text. |
| `icon` | string | – | Font Awesome classes (`"fas fa-user"`); a value not starting with `fa` becomes `"fad fa-{icon}"`. |
| `prepend` / `append` | string | – | Static addon text before/after the control. |
| `items` | `IEnumerable<SelectListItem>` | – | Renders a `<select>`, or checkboxes with `checkboxes`. |
| `checkboxes` | bool | `false` | Render `items` as checkbox list. |
| `password` | bool | `false` | Password input. |
| `number` | bool | `false` | `type="number"` plus hidden `__Invariant` field. |
| `multi-line` / `rows` | bool / int | `false` / `6` | Textarea and its rows. |
| `file-upload` / `multiple-file-upload` | bool | `false` | Bulma file input (single / multiple). |
| `file-upload-accept` | string | – | `accept` attribute of the file input. |
| `multiple-file-upload-files-label` | string | `"Files"` | Text after the count when several files are selected. |
| `format` | string | – | Format string for the value, e.g. `"{0:0.00}"`. |
| `step` / `min` / `max` | string | – | HTML attributes for number/date/time inputs. |
| `required` / `readonly` / `disabled` | bool | `false` | HTML attributes. |
| `auto-complete` | bool? | – | `false` renders `autocomplete="off"`. |
| `size` | `Small`/`Normal`/`Medium`/`Large` | `Normal` | Bulma size classes. |

### `<card>`

```cshtml
<card title="Details" collapsible-start-open="false" class="mb-4">
    Content
</card>
```

renders (formatted):

```html
<div class="mb-4 card">
  <header class="card-header">
    <p class="card-header-title">Details</p>
    <button class="card-header-icon" onclick="/* toggles .card-content and flips the icon */">
      <span class="icon"><i class="far fa-angle-down" style="transform:scaleY(-1)"></i></span>
    </button>
  </header>
  <div class="card-content is-hidden">
    Content
  </div>
</div>
```

Without `title` and `collapsible-start-open` no header is rendered. `collapsible-start-open="true"` renders the card
expanded. `collapsible-icon-class-name` overrides the icon classes (default `far fa-angle-down`).

### `<tabs>` / `<tab>`

```cshtml
<tabs>
    <tab title="General" is-active="true">General content</tab>
    <tab title="History" icon-class-name="fas fa-clock">History content</tab>
    <tab title="Other page" url="/orders/other" />
</tabs>
```

renders (formatted, `onclick` shortened):

```html
<div>
  <div class="tabs is-boxed">
    <ul>
      <li class="is-active"><a href="#" onclick="/* switch tab */ return false;"><span>General</span></a></li>
      <li class=""><a href="#" onclick="/* switch tab */ return false;"><span class="icon is-small"><i class="fas fa-clock"></i></span><span>History</span></a></li>
      <li class=""><a href="/orders/other" onclick=""><span>Other page</span></a></li>
    </ul>
  </div>
  <div class="tab">General content</div>
  <div class="tab is-hidden">History content</div>
  <div class="tab is-hidden"></div>
</div>
```

Tabs without `url` switch panes client-side. Tabs with `url` are plain links (for server-side tabs, set `is-active` on the
current page's tab).

### `SelectLists`

```csharp
using Adliance.AspNetCore.Buddy.Bulma;

SelectLists.For<Country>();                    // enum: text = [Display(Name)] or member name, value = member name
SelectLists.For(Country.Austria);              // same, type taken from the value
SelectLists.For("Yes", "No");                  // values "true"/"false"; default texts are German "Ja"/"Nein"
SelectLists.For(new Dictionary<Guid, string>()); // value = key, text = value
SelectLists.For(new[] { "A", "B" });           // text = value
```

## API overview

- `Adliance.AspNetCore.Buddy.Bulma.TagHelpers`
  - `FieldTagHelper` (`<field>`): complete Bulma form field for a model property. Nested enum `FieldTagHelper.Size`.
  - `CardTagHelper` (`<card>`): Bulma card with optional (collapsible) header.
  - `TabsTagHelper` (`<tabs>`) and `TabTagHelper` (`<tab>`, only inside `<tabs>`): Bulma boxed tabs with panes.
- `Adliance.AspNetCore.Buddy.Bulma`
  - `SelectLists.For(...)`: `IList<SelectListItem>` from enums, booleans, dictionaries and string/object lists.

## Notes

- **No encoding:** `label`, `help`, `warning`, `prepend`, `append`, the card `title` and the tab `title` are written as raw
  HTML. Never pass unencoded user input to them.
- **Font Awesome:** the default card icon (`far fa-angle-down`) and short icon names in `icon="user"` (expanded to the duotone
  `fad fa-user`) need Font Awesome Pro. With the free version, pass full classes, e.g. `icon="fas fa-user"`, and set
  `collapsible-icon-class-name="fas fa-angle-down"`.
- **Card toggle button** has no `type="button"`. A collapsible card inside a `<form>` submits the form when toggled.
- **Tabs:** exactly one `<tab>` should have `is-active="true"`. Without an active tab all panes are hidden and the client-side
  switch script fails.
- **Dates/numbers:** date, time and number fields add a hidden `__Invariant` input so ASP.NET Core binds them with the invariant
  culture (browser format), regardless of the request culture. `DateTime` fields are rendered as `type="date"`; the time
  part is lost on post.
- **Checkbox lists** use the plain property name as `name` (not the `HtmlFieldPrefix`-qualified name), so they don't bind
  inside nested editor templates or prefixed partials.
- `SelectLists.For(string trueText = "Ja", string falseText = "Nein")` is selected by `SelectLists.For()` with no arguments
  and has German default texts.
