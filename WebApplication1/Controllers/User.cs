using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class User : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetUser(string name)
        {
            ViewData["UserGreetings"] = "Hello " + name;
            return View();
        }
    }
}
