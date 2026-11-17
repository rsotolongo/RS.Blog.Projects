using System.Diagnostics;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication1;

/// <summary>
/// Application entry point hooks for ASP.NET.
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}")]
public class Global : HttpApplication
{
    /// <summary>
    /// Initializes the application when it starts.
    /// </summary>
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        RouteConfig.RegisterRoutes(RouteTable.Routes);
    }
}
