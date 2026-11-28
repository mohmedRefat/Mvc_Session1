using Microsoft.AspNetCore.Mvc;

namespace Mvc_Session1.Controllers
{
    public class MiddlewareController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}