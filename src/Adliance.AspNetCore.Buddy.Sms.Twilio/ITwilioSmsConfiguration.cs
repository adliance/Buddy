namespace Adliance.AspNetCore.Buddy.Sms.Twilio;

/// <summary>
/// Credentials and sender number for sending SMS via Twilio with <see cref="TwilioSmser"/>.
/// </summary>
public interface ITwilioSmsConfiguration
{
    /// <summary>
    /// The Account SID of your Twilio account.
    /// </summary>
    string AccountSid { get; }

    /// <summary>
    /// The Auth Token of your Twilio account. 
    /// </summary>
    string AuthToken { get; }

    /// <summary>
    /// The Twilio phone number (or alphanumeric sender ID) the messages are sent from, in E.164 format, e.g. <c>+1234567890</c>.
    /// </summary>
    string FromPhoneNumber { get; }
}
