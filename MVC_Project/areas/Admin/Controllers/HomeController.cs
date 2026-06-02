using Microsoft.AspNetCore.Mvc;

namespace MVC_Project.areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
