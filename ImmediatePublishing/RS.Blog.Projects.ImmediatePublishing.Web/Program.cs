using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapGet("/", static async context => await context.Response.WriteAsync("Hello World!", context.RequestAborted).ConfigureAwait(false));

await app.RunAsync(CancellationToken.None).ConfigureAwait(false);

return 0;
