using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Adliance.AspNetCore.Buddy.Npgsql;

/// <summary>
/// Applies pending Entity Framework Core migrations, e.g. on application startup. Failures are logged as critical instead of
/// thrown, so the application still starts and can report the problem via the health check
/// (<see cref="Extensions.HealthChecksBuilderExtensions"/>).
/// </summary>
public static class PostgresMigration
{
    /// <summary>
    /// Applies all pending migrations of <paramref name="dbContext"/>. Does nothing if <see cref="PostgresDatabaseOptions.EnableMigrations"/>
    /// is <c>false</c>; logs a critical message and returns if no connection string is configured. While migrating, the context's
    /// command timeout is set to <see cref="PostgresDatabaseOptions.MigrationCommandTimeoutSeconds"/> and restored afterwards.
    /// </summary>
    /// <typeparam name="TContext">The <see cref="DbContext"/> type.</typeparam>
    /// <param name="dbContext">The context whose migrations are applied.</param>
    /// <param name="options">The database options.</param>
    /// <param name="logger">Receives the list of applied migrations and failures. If <c>null</c>, failures are swallowed silently.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="OperationCanceledException">Thrown if <paramref name="cancellationToken"/> is canceled; all other exceptions are logged and swallowed.</exception>
    public static async Task Run<TContext>(TContext dbContext, PostgresDatabaseOptions options, ILogger? logger = null, CancellationToken cancellationToken = default) where TContext : DbContext
    {
        if (!options.EnableMigrations)
        {
            return;
        }

        if (!options.IsConfigured)
        {
            logger?.LogCritical("No database is configured.");
            return;
        }

        // The regular command timeout is meant for requests and is far too short for a migration.
        var previousCommandTimeout = dbContext.Database.GetCommandTimeout();
        dbContext.Database.SetCommandTimeout(options.MigrationCommandTimeoutSeconds);

        try
        {
            var waitingMigrations = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();

            if (waitingMigrations.Count > 0)
            {
                logger?.LogInformation("Applying the following migrations:{NewLine}{Migrations}", Environment.NewLine, string.Join(Environment.NewLine, waitingMigrations));
                await dbContext.Database.MigrateAsync(cancellationToken);
                logger?.LogInformation("Applied {Count} migration(s).", waitingMigrations.Count);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger?.LogCritical(ex, "Failed to migrate the database.");
        }
        finally
        {
            dbContext.Database.SetCommandTimeout(previousCommandTimeout);
        }
    }

    /// <summary>
    /// Applies all pending migrations of <typeparamref name="TContext"/>, reading the options from <c>IOptions&lt;TOptions&gt;</c>.
    /// The options must be registered, e.g. with <c>services.Configure&lt;PostgresDatabaseOptions&gt;(configuration.GetSection("Database"))</c>;
    /// otherwise the defaults (no connection string) are used and nothing is migrated.
    /// See <see cref="Run{TContext, TOptions}(IServiceProvider, TOptions, ILogger?, CancellationToken)"/>.
    /// </summary>
    /// <typeparam name="TContext">The registered <see cref="DbContext"/> type.</typeparam>
    /// <typeparam name="TOptions">The options type, <see cref="PostgresDatabaseOptions"/> or a subclass.</typeparam>
    /// <param name="serviceProvider">The application's root service provider, e.g. <c>app.Services</c>.</param>
    /// <param name="logger">The logger; if <c>null</c>, one is created from the registered <see cref="ILoggerFactory"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public static async Task Run<TContext, TOptions>(IServiceProvider serviceProvider, ILogger? logger = null, CancellationToken cancellationToken = default) where TContext : DbContext where TOptions : PostgresDatabaseOptions
    {
        var databaseOptions = serviceProvider.GetRequiredService<IOptions<TOptions>>().Value;
        await Run<TContext, TOptions>(serviceProvider, databaseOptions, logger, cancellationToken);
    }

    /// <summary>
    /// Applies all pending migrations of <typeparamref name="TContext"/>, resolved from a new service scope that is disposed afterwards.
    /// See <see cref="Run{TContext}(TContext, PostgresDatabaseOptions, ILogger?, CancellationToken)"/>.
    /// </summary>
    /// <typeparam name="TContext">The registered <see cref="DbContext"/> type.</typeparam>
    /// <typeparam name="TOptions">The options type, <see cref="PostgresDatabaseOptions"/> or a subclass.</typeparam>
    /// <param name="serviceProvider">The application's root service provider, e.g. <c>app.Services</c>.</param>
    /// <param name="databaseOptions">The database options.</param>
    /// <param name="logger">The logger; if <c>null</c>, one is created from the registered <see cref="ILoggerFactory"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public static async Task Run<TContext, TOptions>(IServiceProvider serviceProvider, TOptions databaseOptions, ILogger? logger = null, CancellationToken cancellationToken = default) where TContext : DbContext where TOptions : PostgresDatabaseOptions
    {
        // Failures are logged instead of thrown, so without a logger they would go unnoticed.
        logger ??= serviceProvider.GetService<ILoggerFactory>()?.CreateLogger(typeof(PostgresMigration));

        // The context belongs to the scope, which disposes it.
        await using var scope = serviceProvider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        await Run(db, databaseOptions, logger, cancellationToken);
    }
}
