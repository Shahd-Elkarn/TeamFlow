using Microsoft.AspNetCore.Mvc;

namespace TeamFlow.MVC.Controllers
{
    public class ProjectsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Kanban()
        {
            return View();
        }
    }
}
