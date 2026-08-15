using JasperFx.CommandLine;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ApplicationLogic.Marten.Tests;

internal static class AssemblyInitializer
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Initialize()
    {
        JasperFxEnvironment.AutoStartHost = true;
    }
}
