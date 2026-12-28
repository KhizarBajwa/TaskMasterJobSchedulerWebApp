using Microsoft.AspNetCore.Mvc;
namespace Presentation.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "JobSchedules");
    public IActionResult Privacy() => View();
}
