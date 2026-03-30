using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CookieAuth.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (username == "admin" && password == "password")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "admin"),

                    // Custom claim
                    new Claim("Department", "HR")
                };

                var Identity = new ClaimsIdentity(claims, "MyCookieAuth");

                var Principal = new ClaimsPrincipal(Identity);

                // Setting security context into cookie
                await HttpContext.SignInAsync("MyCookieAuth", Principal);

                return RedirectToAction(nameof(Index), "Home");
            }
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        public async Task<IActionResult> Logout(string usernam, string password)
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction(nameof(Login));
        }
    }
}
