using System;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Adliance.AspNetCore.Buddy.Npgsql.Extensions;

/// <summary>
/// Extension methods for Hangfire's <see cref="IGlobalConfiguration"/> to store jobs in PostgreSQL via Hangfire.PostgreSql.
/// </summary>
public static class HangfireExtensions
{
    /// <param name="config">The Hangfire configuration.</param>
    extension(IGlobalConfiguration config)
    {
        /// <summary>
        /// Configures Hangfire to use PostgreSQL storage with the options from <c>IOptions&lt;TOptions&gt;</c>, which must be registered
        /// (e.g. <c>services.Configure&lt;PostgresDatabaseOptions&gt;(configuration.GetSection("Database"))</c>).
        /// See <see cref="UsePostgresStorage(IGlobalConfiguration, PostgresDatabaseOptions, PostgreSqlStorageOptions?)"/>.
        /// </summary>
        /// <typeparam name="TOptions">The options type, <see cref="PostgresDatabaseOptions"/> or a subclass.</typeparam>
        /// <param name="services">The service provider passed to <c>AddHangfire((serviceProvider, config) =&gt; ...)</c>.</param>
        /// <param name="storageOptions">Hangfire.PostgreSql options (schema name, polling, ...); defaults to <c>new PostgreSqlStorageOptions()</c>.</param>
        /// <returns>The configuration so that additional calls can be chained.</returns>
        public IGlobalConfiguration UsePostgresStorage<TOptions>(IServiceProvider services, PostgreSqlStorageOptions? storageOptions = null) where TOptions : PostgresDatabaseOptions
        {
            return config.UsePostgresStorage(services.GetRequiredService<IOptions<TOptions>>().Value, storageOptions);
        }

        /// <summary>
        /// Configures Hangfire to use PostgreSQL storage. Builds an <see cref="NpgsqlDataSource"/> from
        /// <see cref="PostgresDatabaseOptions.ConnectionString"/> immediately, with Entra authentication if the connection string
        /// has no password (see <see cref="PostgresEntraAuthentication.Configure(NpgsqlDataSourceBuilder)"/>), and hands its
        /// connections to Hangfire.
        /// </summary>
        /// <param name="dbOptions">The database options.</param>
        /// <param name="storageOptions">Hangfire.PostgreSql options (schema name, polling, ...); defaults to <c>new PostgreSqlStorageOptions()</c>.</param>
        /// <returns>The configuration so that additional calls can be chained.</returns>
        public IGlobalConfiguration UsePostgresStorage(PostgresDatabaseOptions dbOptions, PostgreSqlStorageOptions? storageOptions = null)
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(dbOptions.ConnectionString);
            if (dbOptions.IsConfigured && PostgresEntraAuthentication.IsRequired(dbOptions.ConnectionString))
            {
                PostgresEntraAuthentication.Configure(dataSourceBuilder);
            }

            var dataSource = dataSourceBuilder.Build();
            config.UsePostgreSqlStorage(x => x.UseConnectionFactory(new DataSourceConnectionFactory(dataSource)), storageOptions ?? new PostgreSqlStorageOptions());
            return config;
        }
    }

    private sealed class DataSourceConnectionFactory(NpgsqlDataSource dataSource) : IConnectionFactory
    {
        public NpgsqlConnection GetOrCreateConnection() => dataSource.CreateConnection();
    }
}
