using Oakton;
using Xunit;
using Xunit.v3;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

[assembly: TestFramework(typeof(Helpdesk.Api.Tests.AssemblyFixture))]

namespace Helpdesk.Api.Tests;

public sealed class AssemblyFixture : XunitTestFramework
{
    public AssemblyFixture()
    {
        OaktonEnvironment.AutoStartHost = true;
    }
}
