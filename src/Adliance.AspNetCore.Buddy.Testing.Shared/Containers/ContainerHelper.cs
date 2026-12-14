using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Containers;

/// <summary>
/// Builds and starts a single container (usually the web app under test) with Testcontainers.
/// Used by the fixture for every entry in <see cref="BuddyFixtureOptions{TEntryPoint}.InContainer"/>, but can also be used on its own.
/// </summary>
public static class ContainerHelper
{
    /// <summary>
    /// Starts the container described by <paramref name="options"/> and returns it together with an <see cref="HttpClient"/> for it.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>If <see cref="ContainerOptions.UseLocalAppInstead"/> is set, no container is started; only an HttpClient for that URL is
    /// returned (<see cref="ContainerResult.Image"/> and <see cref="ContainerResult.Container"/> stay <c>null</c>).</item>
    /// <item>If <see cref="ContainerOptions.Image"/> is <c>null</c>, the image <c>localhost/{Repository}:latest</c> is first built from
    /// <see cref="ContainerOptions.DockerFileName"/> in <see cref="ContainerOptions.DockerFileDirectory"/>.</item>
    /// <item>The container joins <see cref="ContainerOptions.Network"/> under <see cref="ContainerOptions.NetworkAlias"/>,
    /// <see cref="ContainerOptions.Port"/> is mapped to a random host port, the environment variable <c>ASPNETCORE_URLS=http://+</c>
    /// is set (Kestrel listens on port 80), followed by all <see cref="ContainerOptions.Configuration"/> entries (which can override it).
    /// Then <see cref="ContainerOptions.ConfigureContainer"/> is applied and the method waits for <see cref="ContainerOptions.WaitStrategy"/>.</item>
    /// </list>
    /// Requires a running Docker daemon.
    /// </remarks>
    /// <param name="options">Describes the container. When called directly (outside of the fixture), <see cref="ContainerOptions.Network"/> must be set.</param>
    /// <returns>The started container, its public URL and an HttpClient whose base address is that URL.</returns>
    public static async Task<ContainerResult> Setup(ContainerOptions options)
    {
        if (options.UseLocalAppInstead != null)
        {
            return new ContainerResult
            {
                Url = options.UseLocalAppInstead,
                Client = new HttpClient
                {
                    BaseAddress = options.UseLocalAppInstead,
                    Timeout = options.ClientTimeout
                }
            };
        }

        var result = new ContainerResult
        {
            Image = options.Image ?? new DockerImage(options.Repository, "localhost", "latest")
        };

        if (options.Image == null)
        {
            await new ImageFromDockerfileBuilder()
                .WithName(result.Image)
                .WithDockerfileDirectory(options.DockerFileDirectory)
                .WithDockerfile(options.DockerFileName)
                .Build()
                .CreateAsync()
                .ConfigureAwait(false);
        }

        var webContainerBuilder = new ContainerBuilder(result.Image)
            .WithNetwork(options.Network)
            .WithNetworkAliases(options.NetworkAlias)
            .WithPortBinding(options.Port, true)
            .WithEnvironment("ASPNETCORE_URLS", "http://+")
            .WithLogger(options.Logger);

        if (options.WaitStrategy != null)
        {
            webContainerBuilder = webContainerBuilder.WithWaitStrategy(options.WaitStrategy);
        }

        foreach (var (key, value) in options.Configuration)
        {
            webContainerBuilder = webContainerBuilder.WithEnvironment(key, value);
        }

        if (options.ConfigureContainer != null)
        {
            webContainerBuilder = options.ConfigureContainer.Invoke(webContainerBuilder);
        }

        result.Container = webContainerBuilder.Build();
        await result.Container.StartAsync().ConfigureAwait(false);
        result.Url = new UriBuilder("http", result.Container.Hostname, result.Container.GetMappedPublicPort(options.Port)).Uri;
        result.Client = new HttpClient
        {
            BaseAddress = result.Url,
            Timeout = options.ClientTimeout
        };
        return result;
    }
}
