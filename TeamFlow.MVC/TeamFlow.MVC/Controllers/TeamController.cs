using Microsoft.AspNetCore.Mvc;

namespace TeamFlow.MVC.Controllers
{
    public class TeamController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
