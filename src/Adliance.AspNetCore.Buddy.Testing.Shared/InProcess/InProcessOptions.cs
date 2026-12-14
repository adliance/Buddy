using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;

/// <summary>
/// Describes how the web app is hosted in the test process (see <see cref="BuddyFixtureOptions{TEntryPoint}.InProcess"/>).
/// </summary>
/// <typeparam name="TEntryPoint">A type from the web app's assembly, usually its <c>Program</c> class.</typeparam>
public class InProcessOptions<TEntryPoint> where TEntryPoint : class
{
    /// <summary>
    /// The content root of the app (where <c>appsettings.json</c>, <c>wwwroot</c> and views are looked up). Default: <c>./</c>
    /// (the current working directory); typically set to the web project's directory, e.g. via
    /// <c>CommonDirectoryPath.GetProjectDirectory().DirectoryPath</c>.
    /// </summary>
    public string ContentRoot { get; set; } = "./";

    /// <summary>
    /// The configuration key under which <see cref="Database.DatabaseResult.DbConnectionStringExternal"/> is added to
    /// <see cref="Configuration"/> if a database is configured. Empty (default) means the connection string is not passed.
    /// </summary>
    public string DbConnectionStringConfigurationKey { get; set; } = "";

    /// <summary>
    /// The hosting environment name of the app. Default: <c>Test</c> (so <c>appsettings.Test.json</c> is loaded).
    /// </summary>
    public string Environment { get; set; } = "Test";

    /// <summary>
    /// If <c>true</c>, the app runs on a real Kestrel server instead of the in-memory TestServer, so it is reachable over the
    /// network, which is required for Playwright browser tests against the in-process app. Default: <c>false</c>.
    /// </summary>
    public bool UseKestrel { get; set; }

    /// <summary>
    /// Additional configuration values for the app (keys use <c>:</c> as section separator). They override the app's
    /// <c>appsettings*.json</c>; environment variables override them. Default: empty.
    /// </summary>
    public Dictionary<string, string?> Configuration { get; set; } = new();

    /// <summary>
    /// Registers services via <c>IWebHostBuilder.ConfigureServices</c>. Default: <c>null</c>.
    /// </summary>
    public Action<IServiceCollection>? ConfigureWebAppServices { get; set; }

    /// <summary>
    /// Registers services via <c>ConfigureTestServices</c>, which runs after the app's own registrations; use it to replace
    /// services with fakes. Default: <c>null</c>.
    /// </summary>
    public Action<IServiceCollection>? ConfigureWebAppTestServices { get; set; }
}
