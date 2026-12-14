using Microsoft.AspNetCore.Mvc.Testing;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;

/// <summary>
/// The in-process app created by <see cref="InProcessHelper.Setup{TEntryPoint}"/>. Disposing it disposes the client and stops the app.
/// </summary>
/// <typeparam name="TEntryPoint">A type from the web app's assembly, usually its <c>Program</c> class.</typeparam>
public class InProcessResult<TEntryPoint> : IAsyncDisposable where TEntryPoint : class
{
    /// <summary>
    /// The configured factory, e.g. to resolve services via <c>Factory.Services</c> or create further clients.
    /// </summary>
    public WebApplicationFactory<TEntryPoint> Factory { get; set; } = null!;

    /// <summary>
    /// An HttpClient for the app, created with <c>Factory.CreateClient()</c>.
    /// </summary>
    public HttpClient Client { get; set; } = null!;

    /// <summary>
    /// Disposes <see cref="Client"/> and <see cref="Factory"/>, which stops the app.
    /// </summary>
    /// <returns>A task that completes when the app has stopped.</returns>
    public async ValueTask DisposeAsync()
    {
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        Client?.Dispose();
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (Factory != null)
        {
            await Factory.DisposeAsync().ConfigureAwait(false);
        }
    }
}
