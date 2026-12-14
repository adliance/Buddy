// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Adliance.AspNetCore.Buddy.Email.Mailjet;

/// <summary>
/// Credentials and options for the Mailjet Send API (v3.1).
/// </summary>
public interface IMailjetConfiguration
{
    /// <summary>
    /// The Mailjet API key (public part of the key pair, "API Key" in the Mailjet account settings).
    /// </summary>
    string PublicApiKey { get; }

    /// <summary>
    /// The Mailjet secret key (private part of the key pair, "Secret Key" in the Mailjet account settings).
    /// </summary>
    string PrivateApiKey { get; }

    /// <summary>
    /// The Mailjet campaign name (<c>CustomCampaign</c>) that every sent email is grouped under in the Mailjet statistics.
    /// </summary>
    string Campaign { get; }
}

// ReSharper disable once UnusedType.Global
/// <summary>
/// Default implementation of <see cref="IMailjetConfiguration"/>, used when binding from an <c>IConfigurationSection</c>
/// (keys <c>PublicApiKey</c>, <c>PrivateApiKey</c>, <c>Campaign</c>).
/// </summary>
public class DefaultMailjetConfiguration : IMailjetConfiguration
{
    /// <inheritdoc cref="IMailjetConfiguration.PublicApiKey"/>
    /// <remarks>JSON key <c>PublicApiKey</c>. Default: empty string.</remarks>
    public string PublicApiKey { get; set; } = "";

    /// <inheritdoc cref="IMailjetConfiguration.PrivateApiKey"/>
    /// <remarks>JSON key <c>PrivateApiKey</c>. Default: empty string.</remarks>
    public string PrivateApiKey { get; set; } = "";

    /// <inheritdoc cref="IMailjetConfiguration.Campaign"/>
    /// <remarks>JSON key <c>Campaign</c>. Default: empty string.</remarks>
    public string Campaign { get; set; } = "";
}
