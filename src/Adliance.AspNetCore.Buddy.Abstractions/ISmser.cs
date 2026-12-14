using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Specifies the contract for an SMS gateway. An implementation is provided by the
/// <c>Adliance.AspNetCore.Buddy.Sms.Twilio</c> package (registered via <c>AddBuddy().AddTwilio(...)</c>).
/// </summary>
public interface ISmser
{
    /// <summary>
    /// Sends the provided <paramref name="text"/> as an SMS to the <paramref name="recipient"/>.
    /// </summary>
    /// <param name="recipient">The phone number of the recipient, preferably in international E.164 format (e.g. <c>+436641234567</c>).</param>
    /// <param name="text">The text of the message.</param>
    /// <returns>A task that completes when the gateway has accepted the message.</returns>
    Task SendAsync(string recipient, string text);
}
