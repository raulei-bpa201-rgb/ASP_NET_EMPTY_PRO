using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>();
            Product product = new Product
            {
                Image = "phone.jpg",
                Name = "iPhone 15",
                Description = "Latest Apple smartphone.",
                Price = 1200,
                DiscountPrice = 999,
                Category = "Electronics",
                Color = "Black"
            };
            products.Add(product);
            return View(products);
        }

        public IActionResult Product()
        {
            return View();
        }

        public IActionResult Detail()
        {
            return View();
        }
    }
}
