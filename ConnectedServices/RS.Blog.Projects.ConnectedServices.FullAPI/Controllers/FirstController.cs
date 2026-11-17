using System.Diagnostics;
using System.Web.Http;

namespace RS.Blog.Projects.ConnectedServices.FullAPI.Controllers;

/// <summary>
/// Sample First API controller.
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}")]
[RoutePrefix("api/first")]
public class FirstController : ApiController
{
    private const int _number = 111;
    private const string _text = "Framework: Full, Controller: First, Method: String";

    /// <summary>
    /// Returns a sample number.
    /// </summary>
    [HttpGet]
    [Route("number")]
    public int NumberMethod()
    {
        return _number;
    }

    /// <summary>
    /// Returns a sample string.
    /// </summary>
    [HttpGet]
    [Route("string")]
    public string StringMethod()
    {
        return _text;
    }
}
