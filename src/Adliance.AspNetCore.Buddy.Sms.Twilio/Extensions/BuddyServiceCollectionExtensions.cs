using System;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Adliance.AspNetCore.Buddy.Sms.Twilio.Extensions;

/// <summary>
/// Extension methods for <see cref="IBuddyServiceCollection"/> to register Twilio as <see cref="ISmser"/>.
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers <paramref name="smsConfiguration"/> as singleton <see cref="ITwilioSmsConfiguration"/> and
    /// <see cref="TwilioSmser"/> as transient <see cref="ISmser"/>.
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="smsConfiguration">The <see cref="ITwilioSmsConfiguration"/> instance.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddTwilio(this IBuddyServiceCollection buddyServices,
        ITwilioSmsConfiguration smsConfiguration)
    {
        buddyServices.Services.AddSingleton(smsConfiguration);
        buddyServices.Services.AddTransient<ISmser, TwilioSmser>();
        return buddyServices;
    }

    /// <summary>
    /// Binds <paramref name="smsConfigurationSection"/> to a <see cref="TwilioSmsConfiguration"/> (keys <c>AccountSid</c>,
    /// <c>AuthToken</c>, <c>FromPhoneNumber</c>) and registers it as singleton <see cref="ITwilioSmsConfiguration"/>, plus
    /// <see cref="TwilioSmser"/> as transient <see cref="ISmser"/>. The section is read once at registration time.
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="smsConfigurationSection">The <see cref="IConfigurationSection"/> configuration section, e.g. <c>configuration.GetSection("Twilio")</c>.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">The section does not exist or has no values.</exception>
    public static IBuddyServiceCollection AddTwilio(this IBuddyServiceCollection buddyServices,
        IConfigurationSection smsConfigurationSection)
    {
        var smsOptions = smsConfigurationSection.Get<TwilioSmsConfiguration>();
        buddyServices.Services.Configure<ITwilioSmsConfiguration>(smsConfigurationSection);
        ArgumentNullException.ThrowIfNull(smsOptions, "SMS Configuration");
        return AddTwilio(buddyServices, smsOptions);
    }
}
