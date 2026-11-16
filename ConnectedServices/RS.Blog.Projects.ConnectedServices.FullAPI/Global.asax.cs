using System;
using System.Diagnostics;
using System.Web;
using System.Web.Http;

namespace RS.Blog.Projects.ConnectedServices.FullAPI;

[DebuggerDisplay("{GetType().Name,nq}")]
public class Global : HttpApplication
{
    protected void Application_Start(object sender, EventArgs e)
    {
        GlobalConfiguration.Configure(RegisterApi);
    }

    private static void RegisterApi(HttpConfiguration config)
    {
        config.MapHttpAttributeRoutes();
    }
}
