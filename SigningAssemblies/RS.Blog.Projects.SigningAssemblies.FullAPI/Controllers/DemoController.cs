using System.Diagnostics;
using System.Web.Http;

namespace RS.Blog.Projects.SigningAssemblies.FullAPI.Controllers;

[DebuggerDisplay("{GetType().Name,nq}")]
[RoutePrefix("api/demo")]
public class DemoController : ApiController
{
    [HttpGet]
    [Route("string")]
    public string StringMethod()
    {
        return nameof(StringMethod);
    }
}
