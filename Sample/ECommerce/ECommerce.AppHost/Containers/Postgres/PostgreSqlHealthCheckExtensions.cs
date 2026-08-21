// Taken from: https://github.com/davidfowl/WaitForDependenciesAspire/blob/main/WaitForDependencies.Aspire.Hosting/PostgreSqlHealthCheckExtensions.cs

using Aspire.Hosting.ApplicationModel;

namespace Aspire.Hosting;

public static class PostgreSqlHealthCheckExtensions
{
    /// <summary>
    /// Adds a health check to the PostgreSQL server resource.
    /// In Aspire 13.x+, health checks for PostgreSQL are built-in.
    /// This method is retained for backward compatibility.
    /// </summary>
    public static IResourceBuilder<PostgresServerResource> WithHealthCheck(this IResourceBuilder<PostgresServerResource> builder) =>
        builder;

    /// <summary>
    /// Adds a health check to the PostgreSQL database resource.
    /// In Aspire 13.x+, health checks for PostgreSQL are built-in.
    /// This method is retained for backward compatibility.
    /// </summary>
    public static IResourceBuilder<PostgresDatabaseResource> WithHealthCheck(this IResourceBuilder<PostgresDatabaseResource> builder) =>
        builder;
}
