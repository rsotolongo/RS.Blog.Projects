using System.Diagnostics;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication1;

[DebuggerDisplay("{GetType().Name,nq}")]
public class Global : HttpApplication
{
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        RouteConfig.RegisterRoutes(RouteTable.Routes);
    }
}
