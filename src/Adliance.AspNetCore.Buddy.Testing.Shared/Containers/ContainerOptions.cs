using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;
using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Containers;

/// <summary>
/// Describes a container to start with <see cref="ContainerHelper.Setup"/>: either the web app built from its Dockerfile
/// (default) or a prebuilt image (<see cref="Image"/>), e.g. a mock service.
/// </summary>
public class ContainerOptions
{
    /// <summary>
    /// The Docker network the container joins. When used in a fixture, this is always overwritten with the fixture's shared
    /// <see cref="BuddyFixtureBase{TOptions,TEntryPoint}.Network"/>. When calling <see cref="ContainerHelper.Setup"/> directly, it must be set.
    /// </summary>
    public INetwork? Network { get; set; }

    /// <summary>
    /// A prebuilt image to use, e.g. from Docker Hub or a local image. If set, no image is built from a Dockerfile and
    /// <see cref="Repository"/>, <see cref="DockerFileName"/> and <see cref="DockerFileDirectory"/> are ignored. Default: <c>null</c>.
    /// </summary>
    public DockerImage? Image { get; set; }

    /// <summary>
    /// The Image name used when building the image from a dockerfile. In that case, the registry is always localhost;
    /// so the resulting full image name is localhost/[repository]:latest. Default: <c>webapp</c>.
    /// </summary>
    public string Repository { get; set; } = "webapp";

    /// <summary>
    /// The name of the dockerfile to use, relative to <see cref="DockerFileDirectory"/>. Only used if <see cref="Image"/> is null.
    /// Default: <c>dockerfile</c>.
    /// </summary>
    public string DockerFileName { get; set; } = "dockerfile";

    /// <summary>
    /// The directory used as Docker build context, which contains the dockerfile. Only used if <see cref="Image"/> is null.
    /// Default: <c>./</c> (the current working directory, usually the test's output directory); typically set to
    /// <c>CommonDirectoryPath.GetSolutionDirectory().DirectoryPath</c>.
    /// </summary>
    public string DockerFileDirectory { get; set; } = "./";

    /// <summary>
    /// The network alias (host name) under which the container is reachable from other containers in the network. Default: <c>webapp</c>.
    /// </summary>
    public string NetworkAlias { get; set; } = "webapp";

    /// <summary>
    /// A dictionary of environment variables to set in the container, i.e. the app's configuration (use <c>__</c> as section
    /// separator, e.g. <c>Smtp__Host</c>). The fixture adds the database connection string and <c>DatabaseType</c> here. Default: empty.
    /// </summary>
    public Dictionary<string, string?> Configuration { get; set; } = new();

    /// <summary>
    /// The wait strategy to determine when the container is ready.
    /// By default (or when set to <c>null</c>), the container is ready when <see cref="Port"/> is available inside the container.
    /// </summary>
    public IWaitForContainerOS? WaitStrategy
    {
        get => field ?? Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(Port);
        set;
    }

    /// <summary>
    /// The port on which the service in the container is listening. It is mapped to a random free host port. Default: <c>80</c>.
    /// </summary>
    public int Port { get; set; } = 80;

    /// <summary>
    /// The logger Testcontainers uses for this container's operations (build, create, start, ...). Default: a new <see cref="InMemoryLogger"/>.
    /// </summary>
    public ILogger Logger { get; set; } = new InMemoryLogger();

    /// <summary>
    /// The configuration key under which the database connection string is stored.
    /// Will be dynamically added to <see cref="Configuration"/> (with <see cref="Database.DatabaseResult.DbConnectionStringInternal"/>)
    /// if a <see cref="BuddyFixtureOptions{TEntryPoint}.Database"/> is configured. Empty (default) means the connection string is not passed.
    /// </summary>
    public string DbConnectionStringConfigurationKey { get; set; } = "";

    /// <summary>
    /// A function to configure the container builder before the container is started, e.g. to add resource mappings, an
    /// entrypoint or further environment variables. Applied after all other settings. Default: <c>null</c>.
    /// </summary>
    public Func<ContainerBuilder, ContainerBuilder>? ConfigureContainer { get; set; }

    /// <summary>
    /// The timeout of <see cref="ContainerResult.Client"/> for HTTP requests to the container. Default: 10 seconds.
    /// </summary>
    public TimeSpan ClientTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Set this to a local URL (eg. of an already running web app); if this value is set, then no container will be started.
    /// This is useful for local debugging scenarios. Default: <c>null</c>.
    /// </summary>
    public Uri? UseLocalAppInstead { get; set; }
}
