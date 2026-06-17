using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using StudentRecordManagementSystem.Models;
using StudentRecordManagementSystem.Services;
using System.Security.Claims;

namespace StudentRecordManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IStudentService _studentService;

        public AccountController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Invigilator"))
                    return RedirectToAction("Dashboard", "Invigilator");

                if (User.IsInRole("Student"))
                    return RedirectToAction("MyRecord", "Student");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _studentService.Login(model.Username, model.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View(model);
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username ?? ""),
        new Claim(ClaimTypes.Role, user.RoleName ?? ""),
        new Claim("UserId", user.UserId.ToString())
    };

            if (user.StudentId.HasValue)
            {
                claims.Add(new Claim("StudentId", user.StudentId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            if (User.IsInRole("Invigilator"))
            {
                return RedirectToAction("Dashboard", "Invigilator");
            }

            if (User.IsInRole("Student"))
            {
                return RedirectToAction("MyRecord", "Student");
            }

            // fallback
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
