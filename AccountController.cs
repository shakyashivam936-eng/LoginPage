using DocumentFormat.OpenXml.Wordprocessing;
using RahulLogin.Filter;
using RahulLogin.HtmlHelper;
using RahulLogin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;

namespace RahulLogin.Controllers
{
    public class AccountController : Controller
    {
        AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            if (Session["Id"] != null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(User u)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(user => user.Email == u.Email))
                {
                    ViewBag.Error = "Email already exists";
                    return View();
                }

                User user1 = new User
                {
                    Name = u.Name,
                    Email = u.Email,
                    PasswordHash = PasswordHelper.HashPassword(u.Password),
                    Password = null
                };
                db.Users.Add(user1);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(u);
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Email, string PasswordHash)
        {
            string hashed = PasswordHelper.HashPassword(PasswordHash);
            var user = db.Users.FirstOrDefault(u => u.Email == Email && u.PasswordHash == hashed);
            if (user != null)
            {
                Session["UserId"] = user.Id;
                Session["UserName"] = user.Name;
                return RedirectToAction("Dashboard");
            }
            ViewBag.Error = "Invalid email or password";
            return View();
        }
        [SessionAuthorize]
        public ActionResult Dashboard()
        {
            //if (Session["UserId"] == null)
            //{
            //    return RedirectToAction("Login");
            //}
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Please provide your email.";
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                // Do not reveal whether the email exists in a real app
                ViewBag.Message = "If an account with that email exists, a reset link has been sent.";
                return View();
            }

            user.ResetToken = Guid.NewGuid().ToString();
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            db.SaveChanges();

            var resetLink = Url.Action("ResetPassword", "Account", new { token = user.ResetToken }, protocol: Request.Url?.Scheme);
            EmailHelper.SendEmail(user.Email, "Reset Password Link", $"Click <a href='{resetLink}'>here</a> to reset your password.");

            ViewBag.Message = "Reset link sent to your email.";
            ViewBag.ResetLink = resetLink; // useful for testing without SMTP
            return View();
        }

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.UtcNow);
            if (user == null)
            {
                return Content("Invalid or expired link");
            }
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string token, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please provide a new password.";
                ViewBag.Token = token;
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.UtcNow);
            if (user == null)
            {
                return Content("Invalid or expired link");
            }

            user.PasswordHash = PasswordHelper.HashPassword(password);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;
            db.SaveChanges();

            return RedirectToAction("Login");
        }
    }
}
