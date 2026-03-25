using Microsoft.AspNetCore.Mvc;

namespace TeamFlow.MVC.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
