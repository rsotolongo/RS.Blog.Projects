using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace RS.Blog.Projects.ImmediatePublishing.Web;

[DebuggerDisplay("{GetType().Name,nq}")]
public class Startup
{
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.UseEndpoints(static endpoints => endpoints.MapGet("/", static async context => await context.Response.WriteAsync("Hello World!", context.RequestAborted)));
    }
}
