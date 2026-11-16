using System.Diagnostics;
using System.Web.Http;

namespace RS.Blog.Projects.ConnectedServices.FullAPI.Controllers;

[DebuggerDisplay("{GetType().Name,nq}")]
[RoutePrefix("api/second")]
public class SecondController : ApiController
{
    private const int _number = 122;
    private const string _text = "Framework: Full, Controller: Second, Method: String";

    [HttpGet]
    [Route("number")]
    public int NumberMethod()
    {
        return _number;
    }

    [HttpGet]
    [Route("string")]
    public string StringMethod()
    {
        return _text;
    }
}
