using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace RS.Blog.Projects.ConnectedServices.CoreAPI.Controllers;

[AllowAnonymous]
[DebuggerDisplay("{GetType().Name,nq}")]
[Route("api/second")]
[Produces("application/json")]
public class SecondController : ControllerBase
{
    private const int _number = 222;
    private const string _text = "Framework: Core, Controller: Second, Method: String";

    [HttpGet("number")]
    [SwaggerOperation(OperationId = "Second_NumberMethod")]
    public int NumberMethod()
    {
        return _number;
    }

    [HttpGet("string")]
    [SwaggerOperation(OperationId = "Second_StringMethod")]
    public string StringMethod()
    {
        return _text;
    }
}
