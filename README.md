# RS.Blog.Projects

Public repository to hold all demo applications and other instruments to support the personal professional blog.

## Solutions

Each folder is a self-contained solution (`.slnx`) with its own `.editorconfig`.

| Folder | Solution | Target | Demonstrates |
| --- | --- | --- | --- |
| `AsyncCommands` | `RS.Blog.Projects.AsyncCommands.WPF.slnx` | .NET 10 (`net10.0-windows`) | Async `ICommand` implementations in a WPF app |
| `ConnectedServices` | `RS.Blog.Projects.ConnectedServices.slnx` | .NET 10 + .NET Framework 4.8 | OpenAPI connected services: NSwag-generated clients (`Client`) calling an ASP.NET Core API (`CoreAPI`) and an ASP.NET Web API (`FullAPI`) |
| `DeployPackages` | `RS.Blog.Projects.DeployPackages.slnx` | .NET 10 | Packing a NuGet package and pushing it to a feed as part of the build |
| `ImmediatePublishing` | `RS.Blog.Projects.ImmediatePublishing.slnx` | .NET 10 | ASP.NET Core web app (`RS.Blog.Projects.ImmediatePublishing.Web`) |
| `SigningAssemblies` | `RS.Blog.Projects.SigningAssemblies.slnx` | .NET 10 + .NET Framework 4.8 | Signing assemblies on build and publish (`SignAssemblies.targets` / `SignAssemblies.cmd`) |
| `UsingOctopus` | `WebApplication1.slnx` | .NET Framework 4.8 | ASP.NET MVC app packaged with OctoPack for Octopus Deploy |

## Requirements

- Windows
- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 (or the MSBuild that ships with it) with the **ASP.NET and web development** workload, needed for the .NET Framework web projects
- .NET Framework 4.8 targeting pack

## Building

Solutions made only of SDK-style projects build with the .NET CLI:

```bash
dotnet build AsyncCommands/RS.Blog.Projects.AsyncCommands.WPF.slnx
dotnet build DeployPackages/RS.Blog.Projects.DeployPackages.slnx
dotnet build ImmediatePublishing/RS.Blog.Projects.ImmediatePublishing.slnx
```

Solutions that contain a .NET Framework web project (`ConnectedServices`, `SigningAssemblies`, `UsingOctopus`) need Visual Studio's MSBuild:

```bash
msbuild ConnectedServices/RS.Blog.Projects.ConnectedServices.slnx -restore
msbuild SigningAssemblies/RS.Blog.Projects.SigningAssemblies.slnx -restore
msbuild UsingOctopus/WebApplication1.slnx -restore
```

Build the signing solution through the `.slnx` (not the individual projects): `SignAssemblies.targets` relies on `$(SolutionDir)`.

## Code style

`Directory.Build.props` turns on `EnforceCodeStyleInBuild`, and every `.editorconfig` sets analyzer diagnostics to `error`, so style and analyzer violations fail the build. The .NET Framework projects reference `Microsoft.CodeAnalysis.NetAnalyzers` and `Microsoft.CodeAnalysis.CSharp.CodeStyle` to get the same enforcement.

## Notes

- `DeployPackages` pushes the generated package to `C:\Temp\Packages\` using `C:\Temp\nuget.exe` (downloaded on first build).
- NuGet packages in the .NET Framework projects are referenced with `PackageReference` (no `packages.config`).
