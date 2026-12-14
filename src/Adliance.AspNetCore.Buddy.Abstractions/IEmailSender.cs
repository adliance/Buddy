namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// The sender ("From" and optional "Reply-To") of an email sent via <see cref="IEmailer"/>.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// The optional display name shown as the message origin.
    /// </summary>
    string? Name { get; }

    /// <summary>
    /// The email address used as the "From" address.
    /// </summary>
    string EmailAddress { get; }

    /// <summary>
    /// The optional "Reply-To" email address. If <see langword="null"/> or empty, replies go to <see cref="EmailAddress"/>.
    /// </summary>
    string? ReplyToEmailAddress { get; }

    /// <summary>
    /// The optional display name for the "Reply-To" address.
    /// </summary>
    string? ReplyToName { get; }
}

/// <summary>
/// Default mutable implementation of <see cref="IEmailSender"/>.
/// </summary>
public class EmailSender : IEmailSender
{
    /// <inheritdoc />
    public string? Name { get; set; }

    /// <inheritdoc />
    public required string EmailAddress { get; set; }

    /// <inheritdoc />
    public string? ReplyToEmailAddress { get; set; }

    /// <inheritdoc />
    public string? ReplyToName { get; set; }
}
