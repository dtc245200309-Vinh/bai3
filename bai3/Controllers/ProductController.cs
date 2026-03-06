using bai3.Models;
using Microsoft.AspNetCore.Mvc;

namespace bai3.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500, Description ="Powerful laptop" },
            new Product { Id = 2, Name = "Mouse", Price = 600, Description ="Wireless mouse" },
            new Product { Id = 3, Name = "Keyboard", Price = 999, Description = "Mechanical keyboard"}
        };

        
        public IActionResult Index()
        {
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null) 
            {
                return NotFound();
            }
            return View(product);
        }
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            products.Add(product);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product UpdateProduct)
        {
            var p = products.FirstOrDefault(x =>x.Id == UpdateProduct.Id);
            p.Name = UpdateProduct.Name;
            p.Price = UpdateProduct.Price;
            p.Description = UpdateProduct.Description;
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Delete(Product deleteproduct)
        {
            var p = products.FirstOrDefault(x =>x.Id == deleteproduct.Id);
            products.Remove(p);
            return RedirectToAction("Index");
        }
    }
}
