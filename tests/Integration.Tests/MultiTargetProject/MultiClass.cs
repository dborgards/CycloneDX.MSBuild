namespace MultiTargetProject;

/// <summary>
/// Multi-target test class for SBOM generation testing.
/// </summary>
public class MultiTargetClass
{
    public string GetTargetFramework()
    {
#if NET10_0
        return "net10.0";
#elif NETSTANDARD2_0
        return "netstandard2.0";
#else
        return "unknown";
#endif
    }
}
