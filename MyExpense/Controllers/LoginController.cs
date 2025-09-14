using MyExpense.Helper.Crypto;
using MyExpense.Helper.Password;
using MyExpense.Models;
using MyExpense.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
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
        public ActionResult Login([Bind(Include = "Username,Password,RememberMe")] LoginViewModel login)
        {
            if (ModelState.IsValid)
            {
                user user = db.users.FirstOrDefault(u => u.username == login.Username);

                if (user == null || !PasswordHelper.VerifyPassword(user.password, login.Password))
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                    return View(login);
                }

                Session["UserID"] = CryptoHelper.Encrypt(user.userid.ToString());
                Session["UserFullName"] = user.firstname + " " + user.lastname;

                FormsAuthentication.SetAuthCookie(CryptoHelper.Encrypt(user.userid.ToString()), login.RememberMe);
                return RedirectToAction("Index", "Home");
            }
            // If we got this far, something failed; redisplay form
            return View(login);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        public ActionResult ForgotPassword()
        {
            return View();
        }
    }
}