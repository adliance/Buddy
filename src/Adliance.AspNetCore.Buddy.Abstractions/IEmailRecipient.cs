namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// A recipient (To, CC or BCC) of an email sent via <see cref="IEmailer"/>.
/// </summary>
public interface IEmailRecipient
{
    /// <summary>
    /// The optional display name of the recipient. <see langword="null"/> or empty means only the address is used.
    /// </summary>
    string? Name { get; }

    /// <summary>
    /// The email address of the recipient. It is settable because <see cref="EmailerBase"/> overwrites it in place when
    /// <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> is configured.
    /// </summary>
    string EmailAddress { get; set; }
}

/// <summary>
/// Default mutable implementation of <see cref="IEmailRecipient"/>.
/// </summary>
public class EmailRecipient : IEmailRecipient
{
    /// <inheritdoc />
    public string? Name { get; set; }

    /// <inheritdoc />
    public required string EmailAddress { get; set; }
}
