using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace RS.Blog.Projects.ConnectedServices.CoreAPI.Controllers;

/// <summary>
/// Sample First API controller.
/// </summary>
[AllowAnonymous]
[DebuggerDisplay("{GetType().Name,nq}")]
[Route("api/first")]
[Produces("application/json")]
public class FirstController : ControllerBase
{
    private const int _number = 211;
    private const string _text = "Framework: Core, Controller: First, Method: String";

    /// <summary>
    /// Returns a sample number.
    /// </summary>
    [HttpGet("number")]
    [SwaggerOperation(OperationId = "First_NumberMethod")]
    public int NumberMethod()
    {
        return _number;
    }

    /// <summary>
    /// Returns a sample string.
    /// </summary>
    [HttpGet("string")]
    [SwaggerOperation(OperationId = "First_StringMethod")]
    public string StringMethod()
    {
        return _text;
    }
}
