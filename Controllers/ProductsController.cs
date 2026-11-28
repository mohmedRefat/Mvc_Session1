using Microsoft.AspNetCore.Mvc;
using Mvc_Session1.Models;

namespace Mvc_Session1.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> _products = new List<Product>()
        {
            new Product() { Id = 1, Name = "Laptop", Price = 25000 },
            new Product() { Id = 2, Name = "Headphones", Price = 1200 },
            new Product() { Id = 3, Name = "Keyboard", Price = 800 },
        };

        [HttpGet]
        public ViewResult Index()
        {
            return View(_products);
        }

        [HttpGet]
        public JsonResult GetProducts()
        {
            return new JsonResult(_products);
        }

        [HttpGet]
        public IActionResult GetProductById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return Json(product);
        }

        [HttpGet]
        public FileContentResult DownloadFile()
        {
            var bytes = System.IO.File.ReadAllBytes("wwwroot/files/notes.txt");
            return new FileContentResult(bytes, "application/txt");
        }

        [HttpGet]
        public RedirectResult RedirectToUrl()
        {
            return Redirect("https://www.google.com");
        }

        [HttpGet]
        public RedirectToActionResult RedirectToIndex()
        {
            return RedirectToAction("Index", "Products", null);
        }

        [HttpGet]
        public ContentResult Hello()
        {
            return Content("Hello from Mohamed");
        }

        public IActionResult Test(int id)
        {
            if (id == 1)
                return View("Index", _products);
            else if (id == 2)
                return Json(_products[0]);
            else if (id == 3)
                return Redirect("https://www.facebook.com");
            else
                return BadRequest();
        }
    }
}