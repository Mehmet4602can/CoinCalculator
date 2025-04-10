using CoinCalculator.Models;
using CoinCalculator.TokenHandler;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoinCalculator.Controllers
{
    public class SigninController : Controller
    {
        private readonly AppDbContext _context;
        private readonly TokenHandler.TokenHandler _tokenHandler;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly TokenService _tokenService;

        public SigninController(AppDbContext context, TokenHandler.TokenHandler tokenHandler, IConfiguration configuration, TokenService tokenservice)
        {
            _context = context;
            _tokenHandler = tokenHandler;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
            _tokenService = tokenservice;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(string eposta, string password)
        {
            var user = _context.Users.SingleOrDefault(x => x.Email == eposta);
            if (user == null)
            {
                ModelState.AddModelError("", "Hatalı giriş yaptınız.");
                return View();
            }

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Parola, password);
            if (passwordVerificationResult != PasswordVerificationResult.Success)
            {
                ModelState.AddModelError("", "Hatalı giriş yaptınız.");
                return View();
            }

            var token = _tokenHandler.CreateToken(_configuration, user);

            Response.Cookies.Append("AccessToken", token, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Token:Expiration"]))
            });
            return RedirectToAction("Index", "Home");
        }


        public IActionResult LogOut()
        {
            Response.Cookies.Delete("AccessToken");
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult ForgotPassword(string token)
        {
            string email = _tokenService.GetEmailByResetToken(token);
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Geçersiz veya süresi dolmuş bağlantı.");
            }

            ViewBag.Email = email;
            ViewBag.Token = token;
            return View();
        }
        [HttpPost]
        public IActionResult ForgotPassword(string token, string Parola, string AgainParola)
        {
            string email = _tokenService.GetEmailByResetToken(token);
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.ErrorMessage = "Geçersiz veya süresi dolmuş bağlantı.";
            }
            var users = _context.Users.SingleOrDefault(x => x.Email == email);
            if (users == null)
            {
                ViewBag.ErrorMessage = "E-posta hesabı bulunamadı.";
            }
            var hashedPassword = _passwordHasher.HashPassword(users, Parola);
            if (Parola == AgainParola)
            {
                users.Parola = hashedPassword;
            }
            else
            {
                ViewBag.ErrorMessage = "Şifreler uyuşmuyor.";
                return View();
            }
            _tokenService.DeleteResetToken(token);
            return RedirectToAction("Index");
        }
    }
}
