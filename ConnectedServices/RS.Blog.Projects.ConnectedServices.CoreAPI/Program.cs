using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(static c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ConnectedServices API",
        Version = "v1",
        Description = "Description for ConnectedServices API.",
    });
    c.EnableAnnotations();
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();

app.UseSwaggerUI(static c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ConnectedServices API v1");
    c.RoutePrefix = string.Empty;
});

app.MapControllers();

await app.RunAsync(CancellationToken.None).ConfigureAwait(false);

return 0;
