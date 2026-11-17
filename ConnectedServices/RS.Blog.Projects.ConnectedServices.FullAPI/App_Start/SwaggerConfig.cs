using System.Web.Http;
using RS.Blog.Projects.ConnectedServices.FullAPI;
using Swashbuckle.Application;
using WebActivatorEx;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace RS.Blog.Projects.ConnectedServices.FullAPI;

/// <summary>
/// Configures the Swagger documentation endpoints.
/// </summary>
public static class SwaggerConfig
{
    /// <summary>
    /// Registers the Swagger documentation endpoints.
    /// </summary>
    public static void Register()
    {
        GlobalConfiguration.Configuration
            .EnableSwagger(static c =>
            {
                c.SingleApiVersion("v1", "RS.Blog.Projects.ConnectedServices.FullAPI");
                c.PrettyPrint();
            })
            .EnableSwaggerUi(static c => c.DocExpansion(DocExpansion.None));
    }
}
