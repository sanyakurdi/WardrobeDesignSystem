using Microsoft.AspNetCore.Mvc;

namespace WardrobeDesignSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}