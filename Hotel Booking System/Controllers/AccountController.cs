using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Security.Claims;

namespace Hotel_Booking_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                // Nếu đã đăng nhập, chuyển hướng theo role
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Index", "Admin");
                else
                    return RedirectToAction("Index", "Customer");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                Logger.Instance.LogWarning($"Login attempt with invalid model state for email: {model.Email}", "AccountController");
                return View(model);
            }

            var user = _userRepository.GetUserByEmail(model.Email);

            if (user == null || user.Password != model.Password)
            {
                Logger.Instance.LogAuth("Login", "Unknown", model.Email, false);
                Logger.Instance.LogWarning($"Failed login attempt for email: {model.Email}", "AccountController");
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            // Tạo claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(2)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Log successful login
            Logger.Instance.LogAuth("Login", user.Id.ToString(), user.Email, true);
            Logger.Instance.LogInfo($"User {user.Name} ({user.Email}) logged in successfully as {user.Role}", "AccountController");

            // Redirect theo role
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Customer");
            }
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                Logger.Instance.LogWarning($"Registration attempt with invalid model state for email: {model.Email}", "AccountController");
                return View(model);
            }

            if (_userRepository.UserExists(model.Email))
            {
                Logger.Instance.LogWarning($"Registration attempt with existing email: {model.Email}", "AccountController");
                ModelState.AddModelError("Email", "Email đã được sử dụng.");
                return View(model);
            }

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = model.Password, // Trong thực tế nên hash password
                Role = "Customer" // Mặc định là Customer
            };

            _userRepository.Add(user);
            _userRepository.Save();

            Logger.Instance.LogAuth("Register", user.Id.ToString(), user.Email, true);
            Logger.Instance.LogInfo($"New user registered: {user.Name} ({user.Email})", "AccountController");
            Logger.Instance.LogDatabase("INSERT", "Users", $"New customer registered: {user.Email}");

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userName = User.Identity?.Name ?? "Unknown";
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";

            Logger.Instance.LogAuth("Logout", userId, userName, true);
            Logger.Instance.LogInfo($"User {userName} logged out", "AccountController");

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            var userName = User.Identity?.Name ?? "Anonymous";
            var requestedPath = HttpContext.Request.Path;

            Logger.Instance.LogWarning($"Access denied for user {userName} to path: {requestedPath}", "AccountController");

            return View();
        }
    }
}
