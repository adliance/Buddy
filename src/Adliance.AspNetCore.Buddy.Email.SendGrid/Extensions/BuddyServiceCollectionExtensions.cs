using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Email.SendGrid.Extensions;

/// <summary>
/// Registration of <see cref="SendgridEmailer"/> as <see cref="IEmailer"/> on an <see cref="IBuddyServiceCollection"/>
/// (obtained from <c>services.AddBuddy()</c>).
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers the given configuration instances as singletons (<see cref="IEmailConfiguration"/>, <see cref="ISendgridConfiguration"/>)
    /// and <see cref="SendgridEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <remarks>
    /// This is the only registration method of this package; there is no overload that binds an <c>IConfigurationSection</c>.
    /// </remarks>
    /// <param name="services">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfiguration">The common email settings (sender, reply-to, redirect, disable, subject prefix/postfix).</param>
    /// <param name="sendgridConfiguration">The SendGrid API key and category.</param>
    /// <returns>The same <paramref name="services"/> instance, for chaining.</returns>
    /// <example>
    /// <code>
    /// var emailConfig = builder.Configuration.GetSection("Email").Get&lt;DefaultEmailConfiguration&gt;()!;
    /// var sendgridConfig = builder.Configuration.GetSection("SendGrid").Get&lt;MySendgridConfiguration&gt;()!; // your ISendgridConfiguration
    /// builder.Services.AddBuddy().AddSendGrid(emailConfig, sendgridConfig);
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddSendGrid(
        this IBuddyServiceCollection services,
        IEmailConfiguration emailConfiguration,
        ISendgridConfiguration sendgridConfiguration)
    {
        services.Services.AddSingleton(emailConfiguration);
        services.Services.AddSingleton(sendgridConfiguration);
        services.Services.AddTransient<IEmailer, SendgridEmailer>();
        return services;
    }
}
