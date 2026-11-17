using System.Diagnostics;
using System.Web.Http;

namespace RS.Blog.Projects.ConnectedServices.FullAPI.Controllers;

/// <summary>
/// Sample Second API controller.
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}")]
[RoutePrefix("api/second")]
public class SecondController : ApiController
{
    private const int _number = 122;
    private const string _text = "Framework: Full, Controller: Second, Method: String";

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
