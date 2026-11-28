using Microsoft.AspNetCore.Mvc;
using Mvc_Session1.Models;

namespace Mvc_Session1.Controllers
{
    public class BindingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Simple(string name, int age)
        {
            return Content($"name = {name}, age = {age}");
        }

        [HttpGet]
        public IActionResult ById([FromRoute] int id)
        {
            return Content($"id = {id}");
        }

        [HttpGet]
        public IActionResult Mixed([FromRoute] int id, [FromQuery] string name)
        {
            return Content($"id (route) = {id}, name (query) = {name}");
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            return View("Result", product);
        }
    }
}