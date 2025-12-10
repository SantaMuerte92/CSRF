using Microsoft.AspNetCore.Mvc;

namespace CSRF_Ziel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
