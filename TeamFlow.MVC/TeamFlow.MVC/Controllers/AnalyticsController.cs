using Microsoft.AspNetCore.Mvc;

namespace TeamFlow.MVC.Controllers
{
    public class AnalyticsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
