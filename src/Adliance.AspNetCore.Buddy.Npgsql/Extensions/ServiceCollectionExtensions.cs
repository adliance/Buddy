using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Npgsql.Extensions;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> to register a <see cref="DbContext"/> that uses PostgreSQL.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <param name="services">The service collection.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <typeparamref name="T"/> with PostgreSQL, reading <see cref="PostgresDatabaseOptions"/> from the <c>"Database"</c> section of
        /// <paramref name="configuration"/>. See <see cref="AddDatabase{T}(IServiceCollection, PostgresDatabaseOptions)"/>.
        /// </summary>
        /// <typeparam name="T">The <see cref="DbContext"/> type.</typeparam>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The service collection so that additional calls can be chained.</returns>
        /// <example>
        /// <code>
        /// builder.Services.AddDatabase&lt;MyDbContext&gt;(builder.Configuration);
        /// </code>
        /// </example>
        public IServiceCollection AddDatabase<T>(IConfiguration configuration) where T : DbContext
        {
            return services.AddDatabase<T>(configuration.GetSection("Database"));
        }

        /// <summary>
        /// Registers <typeparamref name="T"/> with PostgreSQL, binding <see cref="PostgresDatabaseOptions"/> from <paramref name="configurationSection"/>
        /// (defaults if the section is missing). See <see cref="AddDatabase{T}(IServiceCollection, PostgresDatabaseOptions)"/>.
        /// </summary>
        /// <typeparam name="T">The <see cref="DbContext"/> type.</typeparam>
        /// <param name="configurationSection">The section with the keys of <see cref="PostgresDatabaseOptions"/>.</param>
        /// <returns>The service collection so that additional calls can be chained.</returns>
        public IServiceCollection AddDatabase<T>(IConfigurationSection configurationSection) where T : DbContext
        {
            return services.AddDatabase<T>(configurationSection.Get<PostgresDatabaseOptions>() ?? new PostgresDatabaseOptions());
        }

        /// <summary>
        /// Registers <typeparamref name="T"/> with PostgreSQL using <paramref name="connectionString"/> and default values for all other
        /// <see cref="PostgresDatabaseOptions"/>. See <see cref="AddDatabase{T}(IServiceCollection, PostgresDatabaseOptions)"/>.
        /// </summary>
        /// <typeparam name="T">The <see cref="DbContext"/> type.</typeparam>
        /// <param name="connectionString">The Npgsql connection string; <c>null</c> is treated as empty (not configured).</param>
        /// <returns>The service collection so that additional calls can be chained.</returns>
        public IServiceCollection AddDatabase<T>(string? connectionString) where T : DbContext
        {
            return services.AddDatabase<T>(new PostgresDatabaseOptions { ConnectionString = connectionString ?? string.Empty });
        }

        /// <summary>
        /// Registers <typeparamref name="T"/> via <c>AddDbContext</c> (scoped) with <c>UseNpgsql</c>, the command timeout
        /// <see cref="PostgresDatabaseOptions.CommandTimeoutSeconds"/> and, if the connection string has no password, Entra
        /// authentication with <c>DefaultAzureCredential</c> (see <see cref="PostgresEntraAuthentication"/>).
        /// </summary>
        /// <remarks>
        /// The options are captured at registration time; they are not registered as <c>IOptions&lt;PostgresDatabaseOptions&gt;</c>.
        /// Register them separately if you use <see cref="PostgresMigration.Run{TContext, TOptions}(System.IServiceProvider, Microsoft.Extensions.Logging.ILogger?, System.Threading.CancellationToken)"/>
        /// or <see cref="HangfireExtensions"/> with <c>IOptions</c>. An empty connection string does not fail here, but on first use of the context.
        /// </remarks>
        /// <typeparam name="T">The <see cref="DbContext"/> type.</typeparam>
        /// <param name="options">The database options.</param>
        /// <returns>The service collection so that additional calls can be chained.</returns>
        public IServiceCollection AddDatabase<T>(PostgresDatabaseOptions options) where T : DbContext
        {
            return services.AddDbContext<T>(dbContextOptions => dbContextOptions.UseNpgsql(options.ConnectionString, npgsql =>
            {
                npgsql.CommandTimeout(options.CommandTimeoutSeconds);

                if (options.IsConfigured && PostgresEntraAuthentication.IsRequired(options.ConnectionString))
                {
                    npgsql.ConfigureDataSource(PostgresEntraAuthentication.Configure);
                }
            }));
        }
    }
}
