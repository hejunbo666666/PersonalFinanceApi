using Furion;
using System.Reflection;

namespace PersonalFinanceApi.Web.Entry;

public class SingleFilePublish : ISingleFilePublish
{
    public Assembly[] IncludeAssemblies()
    {
        return Array.Empty<Assembly>();
    }

    public string[] IncludeAssemblyNames()
    {
        return new[]
        {
            "PersonalFinanceApi.Application",
            "PersonalFinanceApi.Core",
            "PersonalFinanceApi.Web.Core"
        };
    }
}