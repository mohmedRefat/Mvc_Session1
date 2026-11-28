using Microsoft.AspNetCore.Mvc;

namespace Mvc_Session1.Controllers
{
    public class RoutingController : Controller
    {
        [Route("routing")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("routing/user/{id:int}")]
        public IActionResult UserById(int id)
        {
            return Content($"User #{id}");
        }

        [Route("routing/range/{n:int:range(10,20)}")]
        public IActionResult InRange(int n)
        {
            return Content($"{n} is between 10 and 20");
        }

        [Route("routing/optional/{id?}")]
        public IActionResult Optional(int? id)
        {
            return Content($"id = {id}");
        }

        [Route("routing/default/{name=Mohamed}")]
        public IActionResult WithDefault(string name)
        {
            return Content($"name = {name}");
        }
    }
}