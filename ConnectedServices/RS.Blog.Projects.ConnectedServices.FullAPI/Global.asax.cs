using System;
using System.Diagnostics;
using System.Web;
using System.Web.Http;

namespace RS.Blog.Projects.ConnectedServices.FullAPI;

/// <summary>
/// Application entry point hooks for ASP.NET.
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}")]
public class Global : HttpApplication
{
    /// <summary>
    /// Initializes the application when it starts.
    /// </summary>
    protected void Application_Start(object sender, EventArgs e)
    {
        GlobalConfiguration.Configure(RegisterApi);
    }

    private static void RegisterApi(HttpConfiguration config)
    {
        config.MapHttpAttributeRoutes();
    }
}
