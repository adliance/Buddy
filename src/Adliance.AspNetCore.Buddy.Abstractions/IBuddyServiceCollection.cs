using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Wrapper around an <see cref="IServiceCollection"/> returned by
/// <see cref="Extensions.ServiceCollectionExtensions.AddBuddy(IServiceCollection)"/>. The individual Buddy packages add
/// extension methods to this interface (e.g. <c>AddSmtp(...)</c>, <c>AddTwilio(...)</c>, <c>AddStorage(...)</c>) so that
/// registrations can be chained: <c>services.AddBuddy().AddSmtp(...).AddTwilio(...)</c>.
/// </summary>
public interface IBuddyServiceCollection
{
    /// <summary>
    /// The underlying ASP.NET Core service collection that registrations are added to.
    /// </summary>
    public IServiceCollection Services { get; }
}

/// <summary>
/// Default implementation of <see cref="IBuddyServiceCollection"/> that simply wraps an <see cref="IServiceCollection"/>.
/// </summary>
public class BuddyServiceCollection : IBuddyServiceCollection
{
    /// <summary>
    /// Wraps the given <paramref name="services"/>. No services are registered by the constructor itself.
    /// </summary>
    /// <param name="services">The service collection to wrap.</param>
    public BuddyServiceCollection(IServiceCollection services)
    {
        Services = services;
    }

    /// <inheritdoc />
    public IServiceCollection Services { get; }
}
