// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Adliance.AspNetCore.Buddy.Email.Smtp;

/// <summary>
/// Connection settings for the SMTP server used by <see cref="SmtpEmailer"/>.
/// </summary>
public interface ISmtpConfiguration
{
    /// <summary>
    /// The host name (or IP address) of the SMTP server to connect to.
    /// </summary>
    string Host { get; }

    /// <summary>
    /// The TCP port to connect to. TLS is negotiated automatically: port 465 uses implicit TLS, any other port uses STARTTLS if the server
    /// offers it and otherwise an unencrypted connection.
    /// </summary>
    int Port { get; }

    /// <summary>
    /// The user name for SMTP authentication. Authentication is only performed if both <see cref="UserName"/> and <see cref="Password"/>
    /// are set (not empty or whitespace).
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// The password for SMTP authentication. Authentication is only performed if both <see cref="UserName"/> and <see cref="Password"/>
    /// are set (not empty or whitespace).
    /// </summary>
    string? Password { get; }
}

// ReSharper disable once UnusedType.Global
/// <summary>
/// Default implementation of <see cref="ISmtpConfiguration"/>, used when binding from an <c>IConfigurationSection</c>
/// (keys <c>Host</c>, <c>Port</c>, <c>UserName</c>, <c>Password</c>).
/// </summary>
public class DefaultSmtpConfiguration : ISmtpConfiguration
{
    /// <inheritdoc />
    /// <remarks>JSON key <c>Host</c>. Default: empty string.</remarks>
    public string Host { get; set; } = "";

    /// <inheritdoc />
    /// <remarks>
    /// JSON key <c>Port</c>. Default: 25.
    /// </remarks>
    public int Port { get; set; } = 25;

    /// <inheritdoc />
    /// <remarks>JSON key <c>UserName</c>. Default: <see langword="null"/> (no authentication).</remarks>
    public string? UserName { get; set; }

    /// <inheritdoc />
    /// <remarks>JSON key <c>Password</c>. Default: <see langword="null"/> (no authentication).</remarks>
    public string? Password { get; set; }
}
