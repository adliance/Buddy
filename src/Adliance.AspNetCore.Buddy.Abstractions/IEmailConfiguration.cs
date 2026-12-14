// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Provider-independent email settings, applied by <see cref="EmailerBase"/> to every email. The email provider packages bind it
/// from the configuration section passed to their <c>AddXyz(IConfigurationSection emailSection, ...)</c> overload into a
/// <see cref="DefaultEmailConfiguration"/>, so the JSON keys equal the property names.
/// </summary>
public interface IEmailConfiguration
{
    /// <summary>
    /// The display name of the default sender, used when no explicit sender is passed. Also used as reply-to display name.
    /// </summary>
    string SenderName { get; }

    /// <summary>
    /// The email address of the default sender, used when no explicit sender is passed.
    /// </summary>
    string SenderAddress { get; }

    /// <summary>
    /// The default "Reply-To" address (can be different from the sender address), used when no explicit sender is passed.
    /// </summary>
    string ReplyToAddress { get; }

    /// <summary>
    /// If not empty, every To, CC and BCC address is replaced by this address (useful for test/staging environments).
    /// The replacement is done in place on the passed <see cref="IEmailRecipient"/> objects. Empty or <see langword="null"/> disables redirection.
    /// </summary>
    string RedirectAllEmailsTo { get; }

    /// <summary>
    /// If not empty, this text is prepended verbatim (no separator is added) to the subject of every email.
    /// </summary>
    string? SubjectPrefix { get; }

    /// <summary>
    /// If not empty, this text is appended verbatim (no separator is added) to the subject of every email.
    /// </summary>
    string? SubjectPostfix { get; }

    /// <summary>
    /// If <see langword="true"/>, all emails are silently discarded: <c>Send</c> returns successfully without contacting the provider.
    /// </summary>
    bool Disable { get; }
}

// ReSharper disable once UnusedType.Global
/// <summary>
/// Default settable implementation of <see cref="IEmailConfiguration"/>, suitable for binding from <c>appsettings.json</c>.
/// All string properties default to <see cref="string.Empty"/>, <see cref="Disable"/> defaults to <see langword="false"/>.
/// </summary>
public class DefaultEmailConfiguration : IEmailConfiguration
{
    /// <inheritdoc cref="IEmailConfiguration.SenderName"/>
    public string SenderName { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.SenderAddress"/>
    public string SenderAddress { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.ReplyToAddress"/>
    public string ReplyToAddress { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.RedirectAllEmailsTo"/>
    public string RedirectAllEmailsTo { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.SubjectPrefix"/>
    public string? SubjectPrefix { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.SubjectPostfix"/>
    public string? SubjectPostfix { get; set; } = string.Empty;

    /// <inheritdoc cref="IEmailConfiguration.Disable"/>
    public bool Disable { get; set; }
}
