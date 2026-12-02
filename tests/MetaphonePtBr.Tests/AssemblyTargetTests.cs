using System.Reflection;
using System.Runtime.Versioning;

namespace MetaphonePtBr.Tests;

/// <summary>Checks which library assembly the runnable consumer loaded.</summary>
public sealed class AssemblyTargetTests
{
    /// <summary>Verifies the referenced assembly target framework.</summary>
    [Fact]
    public void LoadsExpectedLibraryTarget()
    {
#if TEST_NETSTANDARD
        const string ExpectedTarget = ".NETStandard,Version=v2.0";
#else
        const string ExpectedTarget = ".NETCoreApp,Version=v10.0";
#endif
        TargetFrameworkAttribute? framework = typeof(Metaphone).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();

        Assert.NotNull(framework);
        Assert.Equal(ExpectedTarget, framework.FrameworkName);
    }
}
