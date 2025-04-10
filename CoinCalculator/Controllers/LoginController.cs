using CoinCalculator.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoinCalculator.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        public LoginController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        [HttpGet]
        public IActionResult Index()
        {

            return View(new User());
        }

        [HttpPost]
        public async Task<IActionResult> Index(User user, string againPassword)
        {
            if (!ModelState.IsValid)
            {

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(user);

            }

            if (user.Parola == againPassword) // Şifre eşleşmesi kontrolü
            {
                var hashedPassword = _passwordHasher.HashPassword(user, user.Parola);
                var newUser = new User
                {
                    Ad = user.Ad,
                    Soyad = user.Soyad,
                    UserName = user.UserName,
                    Email = user.Email,
                    Parola = hashedPassword
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Signin");
            }
            else
            {
                ModelState.AddModelError("", "Şifreler Eşleşmiyor.");
                return View(user);
            }
        }
    }
}
