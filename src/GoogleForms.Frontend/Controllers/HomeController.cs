using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.Frontend.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
