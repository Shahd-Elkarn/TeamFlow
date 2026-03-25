using Microsoft.AspNetCore.Mvc;

namespace TeamFlow.MVC.Controllers
{
    public class TasksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
