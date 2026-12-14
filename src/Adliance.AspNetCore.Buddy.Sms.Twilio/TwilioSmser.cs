using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Logging;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Adliance.AspNetCore.Buddy.Sms.Twilio;

/// <summary>
/// <see cref="ISmser"/> implementation that sends SMS via the Twilio REST API (<c>MessageResource.CreateAsync</c> of the Twilio SDK).
/// Registered as transient by <see cref="Extensions.BuddyServiceCollectionExtensions"/>.<c>AddTwilio</c>.
/// </summary>
/// <remarks>
/// Every send calls <c>TwilioClient.Init</c>, which sets the credentials of the process-wide static Twilio client; don't use
/// different Twilio accounts in the same process. Recipient and text are logged at debug level, the message SID at information level.
/// </remarks>
public class TwilioSmser : ISmser
{
    #region Constructor

    private readonly ITwilioSmsConfiguration _configuration;
    private readonly ILogger<TwilioSmser> _logger;

    /// <summary>
    /// Creates the SMS client; normally resolved from dependency injection.
    /// </summary>
    /// <param name="configuration">The Twilio credentials and sender number.</param>
    /// <param name="logger">The logger.</param>
    public TwilioSmser(ITwilioSmsConfiguration configuration, ILogger<TwilioSmser> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    #endregion Constructor

    /// <summary>Initialize base client with username and password from the <see cref="ITwilioSmsConfiguration"/>.</summary>
    private void Initialize()
    {
        TwilioClient.Init(_configuration.AccountSid, _configuration.AuthToken);
    }

    /// <summary>
    /// Send a message from the account used in <see cref="ITwilioSmsConfiguration"/> to make the request.
    /// </summary>
    /// <param name="recipient">The destination phone number in E.164 format, e.g. <c>+436641234567</c>.</param>
    /// <param name="text">The text of the message you want to send. Can be up to 1,600 characters in length.</param>
    /// <returns>A task that completes when Twilio has accepted the message.</returns>
    /// <exception cref="global::Twilio.Exceptions.ApiException">Twilio rejected the request, e.g. invalid credentials or phone numbers.</exception>
    public async Task SendAsync(string recipient, string text)
    {
        // ReSharper disable InconsistentLogPropertyNaming
        _logger.LogDebug("Send SMS to {recipient} with {text}", recipient, text);

        Initialize();

        var message = await MessageResource.CreateAsync(
            body: text,
            from: new PhoneNumber(_configuration.FromPhoneNumber),
            to: new PhoneNumber(recipient)
        );

        _logger.LogInformation("SMS sent: {message.Sid}", message.Sid);
    }
}
