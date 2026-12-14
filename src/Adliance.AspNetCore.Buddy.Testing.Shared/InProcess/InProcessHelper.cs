using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;

/// <summary>
/// Hosts the web app inside the test process using <see cref="WebApplicationFactory{TEntryPoint}"/>.
/// </summary>
public static class InProcessHelper
{
    /// <summary>
    /// Creates a <see cref="WebApplicationFactory{TEntryPoint}"/> configured from <paramref name="options"/> and an HttpClient for it.
    /// Creating the client starts the app.
    /// </summary>
    /// <remarks>
    /// Sets the environment and content root, adds <see cref="InProcessOptions{TEntryPoint}.Configuration"/> as in-memory configuration
    /// followed by environment variables (so environment variables win), and registers the service callbacks.
    /// </remarks>
    /// <param name="options">The in-process options.</param>
    /// <typeparam name="TEntryPoint">A type from the web app's assembly, usually its <c>Program</c> class.</typeparam>
    /// <returns>The factory and its HttpClient.</returns>
    public static async Task<InProcessResult<TEntryPoint>> Setup<TEntryPoint>(InProcessOptions<TEntryPoint> options) where TEntryPoint : class
    {
        var factory = new WebApplicationFactory<TEntryPoint>();
        factory = factory.WithWebHostBuilder(config =>
        {
            config.UseEnvironment(options.Environment);
            config.UseContentRoot(options.ContentRoot);

            config.ConfigureAppConfiguration((_, configBuilder) =>
            {
                configBuilder.AddInMemoryCollection(options.Configuration);
                configBuilder.AddEnvironmentVariables();
            });

            if (options.ConfigureWebAppServices != null)
            {
                config.ConfigureServices(options.ConfigureWebAppServices);
            }

            if (options.ConfigureWebAppTestServices != null)
            {
                config.ConfigureTestServices(options.ConfigureWebAppTestServices);
            }
        });

        if (options.UseKestrel)
        {
            factory.UseKestrel();
        }

        await Task.CompletedTask.ConfigureAwait(false);

        var result = new InProcessResult<TEntryPoint>
        {
            Factory = factory,
            Client = factory.CreateClient()
        };
        return result;
    }
}
