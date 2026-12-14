using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices.Extensions;

/// <summary>
/// Registration of <see cref="AzureCommunicationEmailer"/> as <see cref="IEmailer"/> on an <see cref="IBuddyServiceCollection"/>
/// (obtained from <c>services.AddBuddy()</c>).
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers the given configuration instances as singletons (<see cref="IEmailConfiguration"/>, <see cref="IAzureCommunicationConfiguration"/>)
    /// and <see cref="AzureCommunicationEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfiguration">The common email settings (sender, reply-to, redirect, disable, subject prefix/postfix).</param>
    /// <param name="azureCommunicationConfiguration">The ACS endpoint and access key.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <example>
    /// <code>
    /// services.AddBuddy().AddAzureCommunicationEmail(
    ///     new DefaultEmailConfiguration { SenderAddress = "DoNotReply@example.com" },
    ///     new DefaultAzureCommunicationConfiguration { Endpoint = "https://my-acs.europe.communication.azure.com/", AccessKey = "..." });
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddAzureCommunicationEmail(
        this IBuddyServiceCollection buddyServices,
        IEmailConfiguration emailConfiguration,
        IAzureCommunicationConfiguration azureCommunicationConfiguration)
    {
        buddyServices.Services.AddSingleton(emailConfiguration);
        buddyServices.Services.AddSingleton(azureCommunicationConfiguration);
        return AddAzureCommunicationEmail(buddyServices);
    }

    /// <summary>
    /// Binds <see cref="DefaultEmailConfiguration"/> from <paramref name="emailConfigurationSection"/> and
    /// <see cref="DefaultAzureCommunicationConfiguration"/> from <paramref name="azureCommunicationConfigurationSection"/>, registers both as
    /// singletons and registers <see cref="AzureCommunicationEmailer"/> as transient <see cref="IEmailer"/>.
    /// </summary>
    /// <remarks>
    /// The sections are bound once, at registration time; later configuration reloads are not picked up.
    /// </remarks>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <param name="emailConfigurationSection">The common email section, typically <c>Configuration.GetSection("Email")</c>.</param>
    /// <param name="azureCommunicationConfigurationSection">The ACS section, e.g. <c>Configuration.GetSection("AzureCommunicationEmail")</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    /// <exception cref="Exception">One of the sections is missing or empty and cannot be bound.</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddBuddy().AddAzureCommunicationEmail(
    ///     builder.Configuration.GetSection("Email"),
    ///     builder.Configuration.GetSection("AzureCommunicationEmail"));
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddAzureCommunicationEmail(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection emailConfigurationSection,
        IConfigurationSection azureCommunicationConfigurationSection)
    {
        var emailOptions = emailConfigurationSection.Get<DefaultEmailConfiguration>() ?? throw new Exception($"Unable to load email configuration from {emailConfigurationSection.Path}.");
        buddyServices.Services.Configure<IEmailConfiguration>(emailConfigurationSection);

        var azureCommunicationOptions = azureCommunicationConfigurationSection.Get<DefaultAzureCommunicationConfiguration>() ?? throw new Exception($"Unable to load azure communication configuration from {azureCommunicationConfigurationSection.Path}.");
        buddyServices.Services.Configure<IAzureCommunicationConfiguration>(azureCommunicationConfigurationSection);

        return AddAzureCommunicationEmail(buddyServices, emailOptions, azureCommunicationOptions);
    }

    /// <summary>
    /// Registers only <see cref="AzureCommunicationEmailer"/> as transient <see cref="IEmailer"/>. <see cref="IEmailConfiguration"/> and
    /// <see cref="IAzureCommunicationConfiguration"/> must be registered in the service collection separately.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection returned by <c>services.AddBuddy()</c>.</param>
    /// <returns>The same <paramref name="buddyServices"/> instance, for chaining.</returns>
    public static IBuddyServiceCollection AddAzureCommunicationEmail(
        this IBuddyServiceCollection buddyServices)
    {
        buddyServices.Services.AddTransient<IEmailer, AzureCommunicationEmailer>();
        return buddyServices;
    }
}
