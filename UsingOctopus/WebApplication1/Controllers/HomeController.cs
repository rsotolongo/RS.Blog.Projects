using System.Diagnostics;
using System.Web.Mvc;

namespace WebApplication1.Controllers;

[AllowAnonymous]
[DebuggerDisplay("{GetType().Name,nq}")]
public sealed class HomeController : Controller
{
    [HttpGet]
    public ActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public ActionResult About()
    {
        ViewBag.Message = "Your application description page.";

        return View();
    }

    [HttpGet]
    public ActionResult Contact()
    {
        ViewBag.Message = "Your contact page.";

        return View();
    }
}
