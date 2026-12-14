using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Containers;

/// <summary>
/// A container started by <see cref="ContainerHelper.Setup"/>. Disposing it disposes the HttpClient and stops and removes the container
/// (the image is kept).
/// </summary>
public class ContainerResult : IAsyncDisposable
{
    /// <summary>
    /// The image the container was started from (built from the Dockerfile or <see cref="ContainerOptions.Image"/>).
    /// <c>null</c> when <see cref="ContainerOptions.UseLocalAppInstead"/> was used.
    /// </summary>
    public IImage Image { get; internal set; } = null!;

    /// <summary>
    /// The running Testcontainers container, e.g. to read its logs with <c>GetLogsAsync()</c>.
    /// <c>null</c> when <see cref="ContainerOptions.UseLocalAppInstead"/> was used.
    /// </summary>
    public IContainer Container { get; internal set; } = null!;

    /// <summary>
    /// The URL under which the container is reachable from the test process (<c>http://{docker host}:{mapped port}</c>), or
    /// <see cref="ContainerOptions.UseLocalAppInstead"/>.
    /// </summary>
    public Uri Url { get; internal set; } = null!;

    /// <summary>
    /// An HttpClient with <see cref="Url"/> as base address and <see cref="ContainerOptions.ClientTimeout"/> as timeout.
    /// </summary>
    public HttpClient Client { get; set; } = null!;

    /// <summary>
    /// Disposes <see cref="Client"/> and stops and removes <see cref="Container"/>.
    /// </summary>
    /// <returns>A task that completes when the container has been removed.</returns>
    public async ValueTask DisposeAsync()
    {
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        Client?.Dispose();
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (Container != null)
        {
            await Container.DisposeAsync().ConfigureAwait(false);
        }
    }
}
