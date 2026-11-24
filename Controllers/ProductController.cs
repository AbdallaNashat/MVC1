using Microsoft.AspNetCore.Mvc;
using MVC1.Models;

namespace MVC1.Controllers
{
    public class ProductController : Controller
    {


        // Actions 
        [HttpPost]
        public List<Product> GetProducts()
        {
            //BaseUrl/Product/GetProducts
            return new List<Product>()
            {
                new Product { Id = 1, Name = "Product 1", price = 10 },
                new Product { Id = 2, Name = "Product 2", price = 20 },
                new Product { Id = 3, Name = "Product 3", price = 30 }
            };
        }
        //BaseUrl/Product/GetProductById 
        [HttpGet]
        public Product GetProductById(int id)
        {
            return new Product() { Id = 1, Name = "Sample Product", price = 20 };
        }

        [HttpGet]
        public JsonResult GetProduct()
        {
            //BaseUrl/Product/GetProducts
            return new JsonResult(new List<Product>()
            {
                new Product { Id = 1, Name = "Product 1", price = 10 },
                new Product { Id = 2, Name = "Product 2", price = 20 },
                new Product { Id = 3, Name = "Product 3", price = 30 }
            });
        }
        public ViewResult Index()
        {
            return new ViewResult();
        }

        public FileContentResult DownloadFile()
        {
            byte[] bytes = System.IO.File.ReadAllBytes("wwwroot/files/note.txt");
            return new FileContentResult(bytes, "application/text");
        }
        [HttpGet]
        public RedirectResult RedirecToUrl()
        {
            return new RedirectResult("https://www.google.com");
        }
        public RedirectToActionResult RedirectAction()
        {
            return new RedirectToActionResult("RedirecToUrl", "Product", null);
        }

        public IActionResult Test(int id)
        {
            if (id == 1)
            {
                return View();
            }
            else if (id == 2)
            {
                return Json(new { message = "Test Action with id = 2" });
            }
            else if (id == 3)
            {
                return RedirectToAction("https://www.facebook.com");
            }
            else
            {
                return View();
            }
        }
    }
}

