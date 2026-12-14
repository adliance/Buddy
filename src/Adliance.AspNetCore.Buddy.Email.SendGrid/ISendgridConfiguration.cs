namespace Adliance.AspNetCore.Buddy.Email.SendGrid;

/// <summary>
/// Settings for the SendGrid v3 Mail Send API.
/// </summary>
/// <remarks>
/// This package ships no default implementation and no <c>IConfigurationSection</c> overload; implement this interface yourself
/// (e.g. a small class bound from configuration) and pass it to
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddSendGrid"/>.
/// </remarks>
public interface ISendgridConfiguration
{
    /// <summary>
    /// The SendGrid API key (needs at least the "Mail Send" permission).
    /// </summary>
    string SendgridSecret { get; }

    /// <summary>
    /// The category that is attached to every sent message (SendGrid <c>categories</c>), e.g. to filter statistics per application.
    /// The name may not exceed 255 characters.
    /// </summary>
    string SendgridLabel { get; }
}
