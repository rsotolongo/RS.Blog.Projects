using System.Diagnostics;
using System.Web.Http;

namespace RS.Blog.Projects.SigningAssemblies.FullAPI.Controllers;

/// <summary>
/// Sample Demo API controller.
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}")]
[RoutePrefix("api/demo")]
public class DemoController : ApiController
{
    /// <summary>
    /// Returns a sample string.
    /// </summary>
    [HttpGet]
    [Route("string")]
    public string StringMethod()
    {
        return nameof(StringMethod);
    }
}
