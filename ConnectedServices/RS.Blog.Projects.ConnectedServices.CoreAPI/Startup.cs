using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

namespace RS.Blog.Projects.ConnectedServices.CoreAPI;

[DebuggerDisplay("{GetType().Name,nq}")]
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddSwaggerGen(static c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ConnectedServices API",
                Version = "v1",
                Description = "Description for ConnectedServices API.",
            });
            c.EnableAnnotations();
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseSwagger();

        app.UseSwaggerUI(static c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "ConnectedServices API v1");
            c.RoutePrefix = string.Empty;
        });

        app.UseRouting();

        app.UseEndpoints(static endpoints => endpoints.MapControllers());
    }
}
