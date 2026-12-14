# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Bulma** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- The package now ships a README, this CHANGELOG and complete XML documentation for all public types and members.
  The tag helper attributes are also documented in Razor IntelliSense.

## 8.2.0.x (8.2.0.1 – 8.2.0.12, 2025-12-12 – 2026-11-26)

Target framework: net8.0

### Dependencies
- No functional changes. Code formatting and regular dependency updates only (Adliance.AspNetCore.Buddy 8.0.0.12 → 8.2.0.11).

## 8.0.0.x (8.0.0.2 – 8.0.0.29, 2024-03-15 – 2025-11-18)

Target framework: net8.0

### Breaking
- Requires .NET 8 (`net8.0`). (8.0.0.2, 2024-03-15)
- `<field>` text-like inputs only render attributes that have a value. An empty `placeholder=""` is no longer emitted when
  `placeholder` is not set. `step`, `min` and `max` now apply to all text-like inputs, not only to number/date inputs. (8.0.0.27, 2025-07-29)

### Added
- `<field disabled>` is also applied to selects. (8.0.0.6, 2024-07-17)
- `<field size="Small|Normal|Medium|Large">` (`FieldTagHelper.Size`) for label, control, addons and help. (8.0.0.7, 2024-10-07)
- `<field file-upload-accept="...">` sets the `accept` attribute of file inputs. (8.0.0.8, 2024-10-18)
- `<field multiple-file-upload multiple-file-upload-files-label="...">` for multi-file upload. (8.0.0.13, 2025-05-18)
- `<field step="..." min="..." max="...">` for number and date inputs. (8.0.0.20, 2025-05-21)
- Number and date fields render a hidden `__Invariant` field, so ASP.NET Core binds them with the invariant culture.
  (8.0.0.21, 2025-05-22)
- `<field readonly>` and `<field disabled>` for single checkboxes. (8.0.0.25, 2025-07-16)
- `DateOnly` (`type="date"`) and `TimeOnly` (`type="time"`) properties, also with the hidden `__Invariant` field. (8.0.0.26, 2025-07-17)
- `<field required>` for inputs, selects and checkboxes. (8.0.0.27, 2025-07-29)
- `<field warning="...">` and `<field is-warning>`, plus Bulma state classes on the control: `is-danger` on a model error,
  `is-warning` otherwise. (8.0.0.29, 2025-11-18)
- `<field format="...">` format string for text and number values. (8.0.0.29, 2025-11-18)

### Fixed
- `<tabs>` rendered no tabs because the child `<tab>` tag helpers were not executed. (8.0.0.23, 2025-06-04)
- Textareas got the `input` instead of the `textarea` CSS class (regression from 8.0.0.27). (8.0.0.28, 2025-08-11)
- The hidden `__Invariant` field now includes the `HtmlFieldPrefix`, so prefixed/nested fields bind correctly. (8.0.0.29, 2025-11-18)

## 7.0.0.x (7.0.0.1 – 7.0.0.12, 2023-02-13 – 2023-11-20)

Target framework: net7.0

### Breaking
- Requires .NET 7 (`net7.0`). (7.0.0.1, 2023-02-13)

### Added
- `<card>` tag helper (`CardTagHelper`) with `title`, `collapsible-start-open` and `collapsible-icon-class-name`. Custom
  `class` attributes are kept. (7.0.0.1, 2023-02-13)
- `<tabs>` / `<tab>` tag helpers (`TabsTagHelper`, `TabTagHelper`) with `title`, `url`, `is-active` and `icon-class-name`.
  (7.0.0.1, 2023-02-13)
- `<field auto-complete="false">` renders `autocomplete="off"`. (7.0.0.11, 2023-11-09)

## 6.0.x (6.0.2 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: net6.0

### Breaking
- `SelectList` was renamed to `SelectLists`.
  (6.0.7, 2022-07-10)
- `<field items="...">` now renders a checkbox list only when the `checkboxes` attribute is set. Before, a collection model
  type selected the checkbox list automatically. A select also requires `asp-for` now. (6.0.9, 2022-07-23)

### Added
- Initial release: `<field>` tag helper (`asp-for`, `label`, `icon`, `help`, `placeholder`, `items`, `multi-line`, `rows`,
  `password`, `readonly`, `disabled`) and `SelectList.For(...)` for enums, yes/no and `IDictionary<Guid, string>`. (6.0.2, 2022-06-08)
- `<field file-upload>` (Bulma file input). (6.0.7, 2022-07-10)
- `<field prepend="..." append="...">` addons and `<field number>`. (6.0.7, 2022-07-10)
- `SelectLists.For<TEnum>()`, `For(IDictionary<string, string>)`, `For(IEnumerable<string>)` and `For(IEnumerable<object>)`.
  (6.0.7, 2022-07-10)
- `icon` accepts full Font Awesome classes (`"fas fa-user"`). Other values are still expanded to `"fad fa-{icon}"`. (6.0.7, 2022-07-10)
- Single checkboxes show `placeholder` as label above the checkbox. (6.0.7, 2022-07-10)
- `<field checkboxes>` to render `items` as checkbox list. (6.0.9, 2022-07-23)
