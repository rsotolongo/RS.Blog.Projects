using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RS.Blog.Projects.SigningAssemblies.CoreAPI.Controllers;

[AllowAnonymous]
[DebuggerDisplay("{GetType().Name,nq}")]
[Route("api/demo")]
[Produces("application/json")]
public class DemoController : ControllerBase
{
    [HttpGet("string")]
    public string StringMethod()
    {
        return nameof(StringMethod);
    }
}
