using System;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Adliance.AspNetCore.Buddy.Email.Mailjet.Extensions;

/// <summary>
/// Registration of <see cref="MailjetEmailer"/> as <see cref="IEmailer"/> on an <see cref="IBuddyServiceCollection"/>
/// (obtained from <c>services.AddBuddy()</c>).
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers the given configuration instances as singletons (<see cref="IEmailConfiguration"/>, <see cref="IMailjetConfiguration"/>)
    /// and <see cref="MailjetEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfiguration">The common email settings (sender, reply-to, redirect, disable, subject prefix/postfix).</param>
    /// <param name="mailjetConfiguration">The Mailjet API credentials and campaign.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <example>
    /// <code>
    /// services.AddBuddy().AddMailjet(
    ///     new DefaultEmailConfiguration { SenderName = "Example", SenderAddress = "noreply@example.com" },
    ///     new DefaultMailjetConfiguration { PublicApiKey = "...", PrivateApiKey = "...", Campaign = "my-app" });
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddMailjet(
        this IBuddyServiceCollection buddyServices,
        IEmailConfiguration emailConfiguration,
        IMailjetConfiguration mailjetConfiguration)
    {
        buddyServices.Services.AddSingleton(emailConfiguration);
        buddyServices.Services.AddSingleton(mailjetConfiguration);
        return AddMailjet(buddyServices);
    }

    /// <summary>
    /// Binds <see cref="DefaultEmailConfiguration"/> from <paramref name="emailConfigurationSection"/> and
    /// <see cref="DefaultMailjetConfiguration"/> from <paramref name="mailjetConfigurationSection"/>, registers both as singletons and
    /// registers <see cref="MailjetEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <remarks>
    /// The sections are bound once, at registration time; later configuration reloads are not picked up.
    /// </remarks>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfigurationSection">The common email section, typically <c>Configuration.GetSection("Email")</c>.</param>
    /// <param name="mailjetConfigurationSection">The Mailjet section, e.g. <c>Configuration.GetSection("Mailjet")</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <exception cref="Exception">One of the sections is missing or empty and cannot be bound.</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddBuddy().AddMailjet(
    ///     builder.Configuration.GetSection("Email"),
    ///     builder.Configuration.GetSection("Mailjet"));
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddMailjet(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection emailConfigurationSection,
        IConfigurationSection mailjetConfigurationSection)
    {
        var emailOptions = emailConfigurationSection.Get<DefaultEmailConfiguration>() ?? throw new Exception($"Unable to load email configuration from {emailConfigurationSection.Path}.");
        buddyServices.Services.Configure<IEmailConfiguration>(emailConfigurationSection);

        var mailjetOptions = mailjetConfigurationSection.Get<DefaultMailjetConfiguration>() ?? throw new Exception($"Unable to load mailjet configuration from {mailjetConfigurationSection.Path}.");
        buddyServices.Services.Configure<IMailjetConfiguration>(mailjetConfigurationSection);

        return AddMailjet(buddyServices, emailOptions, mailjetOptions);
    }

    /// <summary>
    /// Registers only <see cref="MailjetEmailer"/> as transient <see cref="IEmailer"/>. <see cref="IEmailConfiguration"/> and
    /// <see cref="IMailjetConfiguration"/> must be registered in the service collection separately.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    public static IBuddyServiceCollection AddMailjet(
        this IBuddyServiceCollection buddyServices)
    {
        buddyServices.Services.AddTransient<IEmailer, MailjetEmailer>();
        return buddyServices;
    }
}
