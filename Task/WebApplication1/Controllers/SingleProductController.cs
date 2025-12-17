using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class SinglePageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

