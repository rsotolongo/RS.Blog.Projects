using System.Web;
using System.Web.Mvc;

namespace WebApplication1;

/// <summary>
/// Configures the global MVC filters.
/// </summary>
public static class FilterConfig
{
    /// <summary>
    /// Registers the global MVC filters.
    /// </summary>
    public static void RegisterGlobalFilters(GlobalFilterCollection filters)
    {
        filters.Add(new HandleErrorAttribute());
    }
}
