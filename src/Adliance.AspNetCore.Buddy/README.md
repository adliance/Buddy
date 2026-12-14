# Adliance.AspNetCore.Buddy

General-purpose ASP.NET Core helpers used across Adliance projects: API key and HTTP Basic authentication handlers,
typed cookie helpers, absolute URL generation, view title/CSS-class helpers, `DisplayAttribute` lookup for enums,
and a scoped culture switcher. Built on the ASP.NET Core shared framework (`Microsoft.AspNetCore.App`), no other
dependencies.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy
```

Target framework: `net8.0`. Depends on: `Microsoft.AspNetCore.App` framework reference only.

## Setup

Only the authentication handlers need registration. All other helpers are extension methods or plain classes.

### API key authentication

Implement `IApiKeyAuthenticationConfiguration` (where to read the key from) and `IApiKeyAuthenticationService` (how to
validate it), then register both with `AddApiKey<TAuthConfiguration, TAuthService>()`. Both types are registered as transient.

```csharp
using Adliance.AspNetCore.Buddy.Authentication;

builder.Services
    .AddAuthentication(ApiKeyAuthenticationDefaults.AuthenticationScheme) // "ApiKey"
    .AddApiKey<ApiKeyConfiguration, ApiKeyService>();

public class ApiKeyConfiguration : IApiKeyAuthenticationConfiguration
{
    public string HttpHeaderKey => "X-API-Key"; // header wins over query string if both are present
    public string QueryStringKey => "key";      // "" disables query string lookup
    public bool AllowEmptyApiKey => false;      // true: ValidateKey(null) is called for requests without a key
}

public class ApiKeyService(MyDbContext db) : IApiKeyAuthenticationService
{
    public async Task<ApiKeyAuthenticationServiceResult> ValidateKey(string? apiKey)
    {
        var client = await db.Clients.SingleOrDefaultAsync(x => x.ApiKey == apiKey);
        return new ApiKeyAuthenticationServiceResult
        {
            IsValid = client != null,
            UserName = client?.Name,             // -> ClaimTypes.Name
            Roles = client?.Roles,               // -> ClaimTypes.Role (one claim per role)
            Claims = null                        // optional additional claims
        };
    }
}
```

Overloads: `AddApiKey<TConf, TService>()`, `(string authenticationScheme)`,
`(Action<ApiKeyAuthenticationOptions> configureOptions)`, `(string authenticationScheme, Action<ApiKeyAuthenticationOptions> configureOptions)`.

### HTTP Basic authentication

```csharp
using Adliance.AspNetCore.Buddy.Authentication;

builder.Services
    .AddAuthentication(BasicAuthenticationDefaults.AuthenticationScheme) // "BasicAuthentication"
    .AddBasicAuthentication<BasicAuthService>();

public class BasicAuthService : IBasicAuthenticationService
{
    public Task<BasicAuthenticationUser> AuthenticateAsync(string username, string password)
    {
        // return null for invalid credentials
        return Task.FromResult(username == "admin" && password == "secret"
            ? new BasicAuthenticationUser { Id = "1", Name = "admin" }   // -> NameIdentifier / Name claims
            : null!);
    }
}
```

Overloads mirror `AddApiKey`: `AddBasicAuthentication<TService>()`, `(string authenticationScheme)`,
`(Action<BasicAuthenticationOptions>)`, `(string, Action<BasicAuthenticationOptions>)`.

There is no configuration section; both handlers are configured in code only.

## Usage

### Cookies (`Adliance.AspNetCore.Buddy.Extensions`)

```csharp
using Adliance.AspNetCore.Buddy.Extensions;

// write: Secure, HttpOnly, SameSite=Strict, IsEssential; 365 days unless an expiration is given
Response.Cookies.Set("theme", "dark");
Response.Cookies.Set("pageSize", 50, TimeSpan.FromDays(30));
Response.Cookies.Set("sidebarCollapsed", true);          // stored as "1" / "0"

// read with typed defaults
string? theme = Request.Cookies.Get("theme", "light");
int pageSize = Request.Cookies.Get("pageSize", 20);      // default if missing or not an int
bool collapsed = Request.Cookies.Get("sidebarCollapsed", false);
```

### Absolute URLs

```csharp
using Adliance.AspNetCore.Buddy.Extensions;

// scheme/host/port of the current request
Uri link = Url.GetAbsoluteUri("Details", "Orders", new { id = 5 });

// scheme/host/port of a configured base URL (e.g. in background jobs or behind a proxy)
Uri link2 = Url.GetAbsoluteUri(new Uri("https://shop.example.com"), "Details", "Orders", new { id = 5 });
```

### Page title and CSS class in layouts

```cshtml
@using Adliance.AspNetCore.Buddy.Extensions
@{ ViewContext.SetTitle("Orders"); ViewContext.SetCssClass("page-orders"); }

@* _Layout.cshtml *@
<title>@ViewContext.GetTitle()</title>
<body class="@ViewContext.GetCssClass()">
```

### Enum display names

```csharp
using System.ComponentModel.DataAnnotations;
using Adliance.AspNetCore.Buddy.Extensions;

public enum OrderState { [Display(Name = "Open")] Open, [Display(Name = "In progress")] InProgress }

OrderState.InProgress.GetDisplayName(); // "In progress"
```

### Temporarily switching the culture

```csharp
using Adliance.AspNetCore.Buddy;

using (new CultureSwitcher("de-AT"))
{
    var formatted = 1234.5m.ToString("N2"); // "1.234,50"
}
// CurrentCulture and CurrentUICulture are restored here
```

## API overview

- `Adliance.AspNetCore.Buddy.Authentication`
  - `ApiKeyAuthenticationExtensions.AddApiKey<TConf, TService>(...)`: registers the API key scheme.
  - `IApiKeyAuthenticationConfiguration`: header name, query string name, whether empty keys are allowed.
  - `IApiKeyAuthenticationService` / `ApiKeyAuthenticationServiceResult`: validate a key and return user name, roles and claims.
  - `ApiKeyAuthenticationHandler`, `ApiKeyAuthenticationOptions`, `ApiKeyAuthenticationDefaults` (`"ApiKey"`).
  - `BasicAuthenticationExtensions.AddBasicAuthentication<TService>(...)`: registers the Basic scheme.
  - `IBasicAuthenticationService` / `BasicAuthenticationUser`: verify credentials and return the user.
  - `BasicAuthenticationHandler`, `BasicAuthenticationOptions`, `BasicAuthenticationDefaults` (`"BasicAuthentication"`).
- `Adliance.AspNetCore.Buddy.Extensions`
  - `CookieExtensions`: typed `Get` on `IRequestCookieCollection`, secure `Set` on `IResponseCookies`.
  - `UriHelperExtensions.GetAbsoluteUri(...)`: absolute action URLs from `IUrlHelper`.
  - `ViewExtensions`: `SetTitle`/`GetTitle`, `SetCssClass`/`GetCssClass` on `ViewContext`.
  - `EnumExtensions.GetDisplayName()`: `[Display(Name = ...)]` of an enum value.
- `Adliance.AspNetCore.Buddy`
  - `CultureSwitcher`: `IDisposable` that switches `CurrentCulture`/`CurrentUICulture` and restores them.

## Notes

- **API key handler:** if neither `HttpHeaderKey` nor `QueryStringKey` is set, every authentication attempt throws an
  exception instead of failing. The created identity always uses `"ApiKey"` as its authentication type, even if you
  register the handler under a different scheme name. The challenge sets `WWW-Authenticate: API key, charset="UTF-8"`.
- **Basic handler:** credentials are split at `:`. A password that itself contains `:` is cut off at that character.
  The challenge does not send a `WWW-Authenticate: Basic` header, so browsers don't show a login dialog.
  Exceptions thrown by your `IBasicAuthenticationService` are reported as "Invalid Authorization Header".
- **Cookies** are always `Secure`. They are not sent back over plain HTTP, including local development without HTTPS.
  `CookieExtensions.Delete(cookies, key)` can only be called statically: `Response.Cookies.Delete(key)` binds to the
  built-in `IResponseCookies.Delete` instance method, which has the same effect.
- `GetDisplayName()` throws `InvalidOperationException` for enum values that aren't a single declared member (undefined
  values, combined `[Flags]` values).
- `CultureSwitcher` restores both cultures to the previous *CurrentCulture*. If `CurrentUICulture` differed from
  `CurrentCulture` before, the UI culture is not restored exactly.
- `GetTitle()` / `GetCssClass()` return `null` if nothing was set.
- `Crypto` (hashing, random strings) and the date/time extensions used to be part of this package. They now live in
  `Adliance.Buddy.Crypto` and `Adliance.Buddy.DateTime`.
