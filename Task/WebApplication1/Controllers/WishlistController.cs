using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class WishController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
