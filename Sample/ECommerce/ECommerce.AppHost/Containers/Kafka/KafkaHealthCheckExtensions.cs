// Taken from: https://github.com/davidfowl/WaitForDependenciesAspire/blob/main/WaitForDependencies.Aspire.Hosting/PostgreSqlHealthCheckExtensions.cs

using Aspire.Hosting.ApplicationModel;

namespace Aspire.Hosting;

public static class KafkaHealthCheckExtensions
{
    /// <summary>
    /// Adds a health check to the Kafka server resource.
    /// In Aspire 13.x+, health checks for Kafka are built-in.
    /// This method is retained for backward compatibility.
    /// </summary>
    public static IResourceBuilder<KafkaServerResource> WithHealthCheck(this IResourceBuilder<KafkaServerResource> builder) =>
        builder;
}
