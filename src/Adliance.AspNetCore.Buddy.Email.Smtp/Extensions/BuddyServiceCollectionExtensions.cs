using System;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Adliance.AspNetCore.Buddy.Email.Smtp.Extensions;

/// <summary>
/// Registration of <see cref="SmtpEmailer"/> as <see cref="IEmailer"/> on an <see cref="IBuddyServiceCollection"/>
/// (obtained from <c>services.AddBuddy()</c>).
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers the given configuration instances as singletons (<see cref="IEmailConfiguration"/>, <see cref="ISmtpConfiguration"/>)
    /// and <see cref="SmtpEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfiguration">The common email settings (sender, reply-to, redirect, disable, subject prefix/postfix).</param>
    /// <param name="smtpConfiguration">The SMTP server connection settings.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <example>
    /// <code>
    /// services.AddBuddy().AddSmtp(
    ///     new DefaultEmailConfiguration { SenderName = "Example", SenderAddress = "noreply@example.com" },
    ///     new DefaultSmtpConfiguration { Host = "smtp.example.com", Port = 587, UserName = "user", Password = "secret" });
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddSmtp(
        this IBuddyServiceCollection buddyServices,
        IEmailConfiguration emailConfiguration,
        ISmtpConfiguration smtpConfiguration)
    {
        buddyServices.Services.AddSingleton(emailConfiguration);
        buddyServices.Services.AddSingleton(smtpConfiguration);
        return AddSmtp(buddyServices);
    }

    /// <summary>
    /// Binds <see cref="DefaultEmailConfiguration"/> from <paramref name="emailConfigurationSection"/> and
    /// <see cref="DefaultSmtpConfiguration"/> from <paramref name="smtpConfigurationSection"/>, registers both as singletons and
    /// registers <see cref="SmtpEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <remarks>
    /// The sections are bound once, at registration time; later configuration reloads are not picked up.
    /// </remarks>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfigurationSection">The common email section, typically <c>Configuration.GetSection("Email")</c>.</param>
    /// <param name="smtpConfigurationSection">The SMTP section, e.g. <c>Configuration.GetSection("Smtp")</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <exception cref="ArgumentNullException">One of the sections is missing or empty and cannot be bound.</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddBuddy().AddSmtp(
    ///     builder.Configuration.GetSection("Email"),
    ///     builder.Configuration.GetSection("Smtp"));
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddSmtp(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection emailConfigurationSection,
        IConfigurationSection smtpConfigurationSection)
    {
        var emailOptions = emailConfigurationSection.Get<DefaultEmailConfiguration>();
        buddyServices.Services.Configure<IEmailConfiguration>(emailConfigurationSection);

        var smtpOptions = smtpConfigurationSection.Get<DefaultSmtpConfiguration>();
        buddyServices.Services.Configure<ISmtpConfiguration>(smtpConfigurationSection);

        ArgumentNullException.ThrowIfNull(emailOptions, "Email Configuration");
        ArgumentNullException.ThrowIfNull(smtpOptions, "SMTP Configuration");

        return AddSmtp(buddyServices, emailOptions, smtpOptions);
    }

    /// <summary>
    /// Registers only <see cref="SmtpEmailer"/> as transient <see cref="IEmailer"/>. <see cref="IEmailConfiguration"/> and
    /// <see cref="ISmtpConfiguration"/> must be registered in the service collection separately.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    public static IBuddyServiceCollection AddSmtp(
        this IBuddyServiceCollection buddyServices)
    {
        buddyServices.Services.AddTransient<IEmailer, SmtpEmailer>();
        return buddyServices;
    }
}
