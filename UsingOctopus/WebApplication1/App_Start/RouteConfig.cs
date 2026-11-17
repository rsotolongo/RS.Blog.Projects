using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication1;

/// <summary>
/// Configures the MVC routes.
/// </summary>
public static class RouteConfig
{
    /// <summary>
    /// Registers the MVC routes.
    /// </summary>
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional });
    }
}
