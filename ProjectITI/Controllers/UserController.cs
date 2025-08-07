using Microsoft.AspNetCore.Mvc;
using ProjectITI.Models;
using System.Linq;
using YourNamespace.Context;

namespace YourNamespace.Controllers
{
    public class UserController : Controller
    {
        private AppDbContext db = new AppDbContext();

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
                if (existUser != null)
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    return View(user);
                }

                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                return RedirectToAction("Index", "Product");
            }
            ModelState.AddModelError("", "Invalid Email or Password");
            return View();
        }
    }
}
