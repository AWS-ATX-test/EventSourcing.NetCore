using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Testing;

public static class TestWebHostBuilder
{
    public static IHostBuilder Create(IEnumerable<KeyValuePair<string, string?>> configuration, Action<IServiceCollection>? configureServices = null)
    {
        var projectDir = Directory.GetCurrentDirectory();
        configureServices ??= _ => { };

        return new HostBuilder()
            .ConfigureHostConfiguration(config =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { HostDefaults.EnvironmentKey, "Development" },
                    { HostDefaults.ContentRootKey, projectDir }
                });
            })
            .ConfigureAppConfiguration((context, config) =>
            {
                config
                    .SetBasePath(projectDir)
                    .AddJsonFile("appsettings.json", true)
                    .AddInMemoryCollection(configuration);
            })
            .ConfigureServices(configureServices);
    }
}
