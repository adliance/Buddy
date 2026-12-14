namespace Adliance.AspNetCore.Buddy.Sms.Twilio;

/// <summary>
/// Default, settable implementation of <see cref="ITwilioSmsConfiguration"/>, bound from configuration by
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddTwilio(Adliance.AspNetCore.Buddy.Abstractions.IBuddyServiceCollection, Microsoft.Extensions.Configuration.IConfigurationSection)"/>
/// (keys <c>AccountSid</c>, <c>AuthToken</c>, <c>FromPhoneNumber</c>). All values default to an empty string.
/// </summary>
public class TwilioSmsConfiguration : ITwilioSmsConfiguration
{
    /// <inheritdoc cref="ITwilioSmsConfiguration.AccountSid"/>
    public string AccountSid { get; set; } = "";

    /// <inheritdoc cref="ITwilioSmsConfiguration.AuthToken"/>
    public string AuthToken { get; set; } = "";

    /// <inheritdoc cref="ITwilioSmsConfiguration.FromPhoneNumber"/>
    public string FromPhoneNumber { get; set; } = "";
}
