using Microsoft.AspNetCore.Mvc;

namespace CinemaProject.Areas.Customer.Controllers;

public class HomeController : Controller
{
    [Area("Customer")]
    public IActionResult Index()
    {
        return View();
    }
}
