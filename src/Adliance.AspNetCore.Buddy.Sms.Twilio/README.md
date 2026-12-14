# Adliance.AspNetCore.Buddy.Sms.Twilio

The Twilio Buddy makes sending SMS easy. It implements the `ISmser` interface of `Adliance.AspNetCore.Buddy.Abstractions` with the [Twilio SDK](https://www.twilio.com/docs/sms), so it can also be used by the SMS renderer of `Adliance.AspNetCore.Buddy.Template.Razor`.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Sms.Twilio
```

Target framework: `net8.0` in the source repository; the latest published package (6.0.16) targets `net6.0`. Depends on: `Twilio`, `Adliance.AspNetCore.Buddy.Abstractions` and the `Microsoft.AspNetCore.App` shared framework.

## Setup

The `IBuddyServiceCollection` of the `Adliance.AspNetCore.Buddy.Abstractions` package offers the `AddBuddy` method, which provides `AddTwilio` extensions to add the SMS services.

```c#
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Sms.Twilio.Extensions;

builder.Services.AddBuddy()
    .AddTwilio(builder.Configuration.GetSection("Twilio"));
```

`AddTwilio` registers the configuration as singleton `ITwilioSmsConfiguration` and `TwilioSmser` as transient `ISmser`. There is also an overload `AddTwilio(ITwilioSmsConfiguration)` that takes your own configuration instance. `AddTwilio(IConfigurationSection)` throws `ArgumentNullException` if the section is missing.

### Configuration (appsettings.json)

Add a section in the configuration of your project and add following configuration:

```json
{
  "Twilio": {
    "AccountSid": "your-account-sid",
    "AuthToken": "your-auth-token",
    "FromPhoneNumber": "+1234567890"
  }
}
```

| Key | Type | Default | Description |
|-----|------|---------|-------------|
| `AccountSid` | `string` | `""` | The Account SID of your Twilio account. |
| `AuthToken` | `string` | `""` | The Auth Token of your Twilio account. |
| `FromPhoneNumber` | `string` | `""` | The Twilio phone number the messages are sent from (E.164, e.g. `+1234567890`). |

Look up your API credentials in your Twilio account.

## Usage

Inject `ISmser` and call the `SendAsync` method providing a recipient and a text.

```c#
public class MyService(ISmser smser)
{
    public async Task Notify()
        => await smser.SendAsync("+0987654321", "This is a sample message!");
}
```

Without dependency injection:

```c#
ISmser smser = new TwilioSmser(new TwilioSmsConfiguration
{
    AccountSid = "your-account-sid",
    AuthToken = "your-auth-token",
    FromPhoneNumber = "+1234567890"
}, logger);
await smser.SendAsync("+0987654321", "This is a sample message!");
```

## API overview

- `Adliance.AspNetCore.Buddy.Sms.Twilio.TwilioSmser` – `ISmser` implementation that sends via the Twilio REST API.
- `ITwilioSmsConfiguration` / `TwilioSmsConfiguration` – Twilio credentials and sender number.
- `Adliance.AspNetCore.Buddy.Sms.Twilio.Extensions.BuddyServiceCollectionExtensions.AddTwilio(...)` – DI registration.

## Notes

- **Not actively published:** this package has no CI pipeline anymore, and its last release on nuget.org is 6.0.16 from 2022-11-16 (net6.0, Twilio SDK 5.x). The source in this repository (net8.0, Twilio SDK 8.x) is not available as a package.
- Every send calls `TwilioClient.Init`, which sets the credentials of the static, process-wide Twilio client. Don't use different Twilio accounts in the same process.
- Errors from Twilio (e.g. invalid credentials or phone numbers) are thrown as Twilio SDK exceptions; there is no retry.
- Recipient and message text are logged at debug level.
- A message can be up to 1,600 characters long.
