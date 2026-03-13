using CoreApp2_sir.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreApp2_sir.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Logout()
        {
            //            HttpContext.Session.Remove("username");
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "User");
        }
        [HttpPost]
        public IActionResult Login(UserModel obj)
        {
            if (string.IsNullOrEmpty(obj.UserEmail) || string.IsNullOrEmpty(obj.Password))
            {
                return RedirectToAction("Login", "User");
            }
            bool res = obj.getData(obj);
            if (res)
            {
                HttpContext.Session.SetString("username", obj.UserEmail);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password";
                return View();

            }
        }

        }
    }
