using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeatroUH.Application.DTOs;
using TeatroUH.Application.Interfaces;
using TeatroUH.Domain.Entities;
using TeatroUH.Infrastructure.Data;

namespace TeatroUH.Web.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IAuthService _authService;
        private readonly TeatroUHDbContext _db;

        public CuentaController(IAuthService authService, TeatroUHDbContext db)
        {
            _authService = authService;
            _db = db;
        }

        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("USER_EMAIL");
            var role = HttpContext.Session.GetString("USER_ROLE");

            ViewBag.Email = email;
            ViewBag.Role = role;

            return View();
        }

        // ---------- HISTORIAL ----------
        public async Task<IActionResult> MisReservas()
        {
            var email = HttpContext.Session.GetString("USER_EMAIL");
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction("Login");

            email = email.Trim().ToLower();

            var reservas = await _db.Reservations
                .Include(r => r.Items)
                    .ThenInclude(i => i.Showtime)
                        .ThenInclude(s => s.Play)
                .Where(r => r.CustomerEmail != null && r.CustomerEmail.ToLower() == email)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reservas);
        }

        // ---------- REGISTER ----------
        [HttpGet]
        public IActionResult Register()
        {
            return View(NewRegisterDtoWithCaptcha());
        }

        [HttpPost]
        public IActionResult Register(RegisterDTO model)
        {
            // Captcha
            if (model.CaptchaRespuesta != (model.CaptchaA + model.CaptchaB))
            {
                ModelState.AddModelError("", "Captcha incorrecto.");
                var retry = NewRegisterDtoWithCaptcha();
                retry.Nombre = model.Nombre;
                retry.Email = model.Email;
                return View(retry);
            }

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(model.Nombre))
                ModelState.AddModelError(nameof(model.Nombre), "El nombre es requerido.");

            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError(nameof(model.Email), "El email es requerido.");

            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "La contraseña es requerida.");

            if (!ModelState.IsValid)
            {
                var retry = NewRegisterDtoWithCaptcha();
                retry.Nombre = model.Nombre;
                retry.Email = model.Email;
                return View(retry);
            }

            var user = new User
            {
                Nombre = model.Nombre.Trim(),
                Email = model.Email.Trim(),
                Password = model.Password,
                Role = Role.Comprador
            };

            var ok = _authService.Register(user);
            if (!ok)
            {
                ModelState.AddModelError("", "Ese correo ya está registrado o los datos son inválidos.");
                var retry = NewRegisterDtoWithCaptcha();
                retry.Nombre = model.Nombre;
                retry.Email = model.Email;
                return View(retry);
            }

            // Auto-login
            HttpContext.Session.SetString("USER_EMAIL", user.Email);
            HttpContext.Session.SetString("USER_ROLE", user.Role.ToString());

            return RedirectToAction("Index");
        }

        // ---------- LOGIN ----------
        [HttpGet]
        public IActionResult Login()
        {
            return View(NewLoginDtoWithCaptcha());
        }

        [HttpPost]
        public IActionResult Login(LoginDTO model)
        {
            // Captcha
            if (model.CaptchaRespuesta != (model.CaptchaA + model.CaptchaB))
            {
                ModelState.AddModelError("", "Captcha incorrecto.");
                var retry = NewLoginDtoWithCaptcha();
                retry.Email = model.Email;
                return View(retry);
            }

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError(nameof(model.Email), "El email es requerido.");

            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "La contraseña es requerida.");

            if (!ModelState.IsValid)
            {
                var retry = NewLoginDtoWithCaptcha();
                retry.Email = model.Email;
                return View(retry);
            }

            var email = model.Email.Trim();
            var user = _authService.Login(email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas.");
                var retry = NewLoginDtoWithCaptcha();
                retry.Email = model.Email;
                return View(retry);
            }

            HttpContext.Session.SetString("USER_EMAIL", user.Email);
            HttpContext.Session.SetString("USER_ROLE", user.Role.ToString());

            return RedirectToAction("Index");
        }

        // ---------- LOGOUT ----------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // ===== Helpers =====
        private RegisterDTO NewRegisterDtoWithCaptcha()
        {
            var rnd = new Random();
            return new RegisterDTO
            {
                CaptchaA = rnd.Next(1, 9),
                CaptchaB = rnd.Next(1, 9)
            };
        }

        private LoginDTO NewLoginDtoWithCaptcha()
        {
            var rnd = new Random();
            return new LoginDTO
            {
                CaptchaA = rnd.Next(1, 9),
                CaptchaB = rnd.Next(1, 9)
            };
        }
    }
}
