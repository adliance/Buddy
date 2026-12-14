namespace Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices;

/// <summary>
/// Settings for connecting to an Azure Communication Services (ACS) resource that has a connected email domain.
/// </summary>
public interface IAzureCommunicationConfiguration
{
    /// <summary>
    /// The endpoint URL of the ACS resource, e.g. <c>https://&lt;resource-name&gt;.&lt;region&gt;.communication.azure.com/</c>.
    /// </summary>
    /// <remarks>
    /// This is unique for every Communication Services resource. Must be an absolute URI; it is parsed on every send.
    /// </remarks>
    string Endpoint { get; }

    /// <summary>
    /// The access key of the ACS resource ("Keys" blade in the Azure portal), used as <c>AzureKeyCredential</c>.
    /// </summary>
    string AccessKey { get; }

    /// <summary>
    /// If <see langword="true"/>, open/click tracking (user engagement tracking) is disabled for the sent emails.
    /// </summary>
    /// <remarks>
    /// Engagement tracking also has to be enabled for the email domain resource in the Azure portal for this setting to have any effect.
    /// </remarks>
    bool UserEngagementTrackingDisabled { get; }
}

// ReSharper disable once UnusedType.Global
/// <summary>
/// Default implementation of <see cref="IAzureCommunicationConfiguration"/>, used when binding from an <c>IConfigurationSection</c>
/// (keys <c>Endpoint</c>, <c>AccessKey</c>, <c>UserEngagementTrackingDisabled</c>).
/// </summary>
public class DefaultAzureCommunicationConfiguration : IAzureCommunicationConfiguration
{
    /// <inheritdoc cref="IAzureCommunicationConfiguration.Endpoint"/>
    /// <remarks>JSON key <c>Endpoint</c>. Default: empty string.</remarks>
    public string Endpoint { get; init; } = string.Empty;

    /// <inheritdoc cref="IAzureCommunicationConfiguration.AccessKey"/>
    /// <remarks>JSON key <c>AccessKey</c>. Default: empty string.</remarks>
    public string AccessKey { get; init; } = string.Empty;

    /// <inheritdoc cref="IAzureCommunicationConfiguration.UserEngagementTrackingDisabled"/>
    /// <remarks>JSON key <c>UserEngagementTrackingDisabled</c>. Default: <see langword="true"/> (tracking disabled).</remarks>
    public bool UserEngagementTrackingDisabled { get; init; } = true;
}
