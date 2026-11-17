using System.Diagnostics;
using System.Web.Mvc;

namespace WebApplication1.Controllers;

/// <summary>
/// Sample Home API controller.
/// </summary>
[AllowAnonymous]
[DebuggerDisplay("{GetType().Name,nq}")]
public sealed class HomeController : Controller
{
    /// <summary>
    /// Renders the home page.
    /// </summary>
    [HttpGet]
    public ActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Renders the about page.
    /// </summary>
    [HttpGet]
    public ActionResult About()
    {
        ViewBag.Message = "Your application description page.";

        return View();
    }

    /// <summary>
    /// Renders the contact page.
    /// </summary>
    [HttpGet]
    public ActionResult Contact()
    {
        ViewBag.Message = "Your contact page.";

        return View();
    }
}
