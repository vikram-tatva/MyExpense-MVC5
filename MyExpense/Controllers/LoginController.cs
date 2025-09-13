using MyExpense.Models;
using MyExpense.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MyExpense.Controllers
{
    public class LoginController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login([Bind(Include = "Username,Password")] Login login)
        {
            if (ModelState.IsValid)
            {
                bool isAuthenticated = db.users.Any(u => u.username == login.Username && u.password == login.Password);
                if (!isAuthenticated)
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                    return View(login);
                }

                FormsAuthentication.SetAuthCookie(login.Username, false);
                // Perform authentication logic here
                // If successful, redirect to the dashboard or home page
                return RedirectToAction("Index", "Home");
            }
            // If we got this far, something failed; redisplay form
            return View(login);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            // Clear session or authentication cookies here
            return RedirectToAction("Login");
        }

        public ActionResult ForgotPassword()
        {
            return View();
        }
    }
}