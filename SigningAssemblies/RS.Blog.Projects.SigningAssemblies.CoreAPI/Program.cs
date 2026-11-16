using System.Threading;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using RS.Blog.Projects.SigningAssemblies.CoreAPI;

await Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(static webBuilder => webBuilder.UseStartup<Startup>())
    .Build()
    .RunAsync(CancellationToken.None);

return 0;
