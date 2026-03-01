using System;
using System.Web;
using System.Web.Mvc;
using MedicalApp.Helpers;
using MedicalApp.Models.ViewModels;
using MedicalApp.Repositories;
using MedicalApp.Services;

namespace MedicalApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwtService;

        public AccountController(IUserRepository userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _userRepo.FindByUsername(model.Username);
            if (user == null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Account is disabled. Contact administrator.");
                return View(model);
            }

            var token = _jwtService.GenerateToken(user);

            Response.Cookies.Add(new HttpCookie("jwt_token", token)
            {
                HttpOnly = true,
                Secure = false,
                Expires = DateTime.Now.AddHours(8)
            });

            return user.Role == "Admin"
                ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
                : RedirectToAction("Index", "Dashboard", new { area = "Patient" });
        }

        public ActionResult Logout()
        {
            Response.Cookies.Add(new HttpCookie("jwt_token", "")
            {
                Expires = DateTime.Now.AddDays(-1)
            });
            return RedirectToAction("Login");
        }
    }
}
