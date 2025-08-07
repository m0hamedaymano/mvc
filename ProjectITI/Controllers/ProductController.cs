using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using System.Linq;
using YourNamespace.Context;

namespace YourNamespace.Controllers
{
    public class ProductController : Controller
    {
        private AppDbContext db = new AppDbContext();

        [HttpGet]
        public IActionResult Index()
        {
            var products = db.Products.Include(p => p.Category).ToList();
            return View(products);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null) return RedirectToAction("Index");

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "Name");
            return View();
        }

        [HttpPost]

        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "Name");
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return RedirectToAction("Index");

            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                var oldProduct = db.Products.Find(product.ProductId);
                if (oldProduct == null) return RedirectToAction("Index");

                oldProduct.Title = product.Title;
                oldProduct.Price = product.Price;
                oldProduct.Description = product.Description;
                oldProduct.Quantity = product.Quantity;
                oldProduct.ImagePath = product.ImagePath;
                oldProduct.CategoryId = product.CategoryId;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product == null) return RedirectToAction("Index");

            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
