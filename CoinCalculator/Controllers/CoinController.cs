using CoinCalculator.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Drawing;
using System.Security.Claims;

namespace CoinCalculator.Controllers
{
    public class CoinController : Controller
    {
        private readonly AppDbContext _context;
        //Svn testi icin yorum satiri eklendi.
        public CoinController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddCoin([FromBody] Coin model)
        {
            if (User.Identity.IsAuthenticated)
            {
                var username = User.FindFirstValue(ClaimTypes.Name); // Token'dan kullanıcı adını al
                var user = _context.Users.FirstOrDefault(u => u.UserName.ToLower() == username.ToLower());

                if (user == null)
                {
                    return Json(new { success = false, message = "Kullanıcı bulunamadı!" });
                }

                model.UserId = user.UserId; // UserId'yi ekle
                if(model.CoinAdi != null && model.ToplamFiyat != 0 && model.Alis != 0)
                {
                    _context.Coins.Add(model);
                    _context.SaveChanges();
                    return Json(new { success = true, message = "Coin başarıyla eklendi!" });
                }


                return Json(new { success = false, message = "Lütfen boş alanları doldurunuz." });


            }
            else
            {
                return Json(new { success = false, message = "Lütfen giriş yapın!" });
            }
        }
        public IActionResult GetUserCoins()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Giriş yapan kullanıcının ID'si
                var userCoins = _context.Coins.Where(c => c.UserId == Convert.ToInt32(userId)).ToList();
                Console.WriteLine(userCoins);
                return Json(userCoins);
            }
            else
            {
                return Json(new { success = false, message = "Lütfen giriş yapın!" });
            }
        }
        public JsonResult GetUserCoinData()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var data = _context.Coins
                .Where(x => x.UserId == Convert.ToInt32(userId))
                .Select(x => new
                {
                    x.CoinId, 
                    x.CoinAdi,
                    x.ToplamFiyat,
                    x.Alis,
                    x.Miktar,
                    x.GuncelFiyat,
                    x.KarZarar,
                    x.KzOrani,
                    x.SifiraSifirKurtarma,
                    x.OlasiDurum,
                    x.Zirve
                })
                .ToList();

            return Json(data);
        }
        [HttpPost]
        public IActionResult UpdateUserCoinData([FromBody] Coin model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Giriş yapan kullanıcının ID'si

            // Kullanıcının coin verisini buluyoruz
            var existingData = _context.Coins.FirstOrDefault(x => x.CoinId == model.CoinId && x.UserId == Convert.ToInt32(userId));

            if (existingData != null)
            {
                // Veriyi güncelliyoruz
                existingData.Alis = model.Alis;
                existingData.OlasiDurum = model.OlasiDurum;
                existingData.ToplamFiyat = model.ToplamFiyat;
                existingData.GuncelFiyat = model.GuncelFiyat;
                existingData.KarZarar = model.KarZarar;
                existingData.KzOrani = model.KzOrani;
                existingData.Miktar = model.Miktar;
                existingData.Zirve = model.Zirve;
                existingData.SifiraSifirKurtarma = model.SifiraSifirKurtarma;

                // Veritabanını güncelliyoruz
                _context.SaveChanges();

                // Başarılı dönüş
                return Json(new { success = true, message = "Veri başarıyla güncellendi." });
            }

            // Eğer veri bulunamazsa
            return Json(new { success = false, message = "Kayıt bulunamadı." });
        }
        public IActionResult DeleteCoin(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var coin = _context.Coins.FirstOrDefault(c => c.CoinId == id && c.UserId == Convert.ToInt32(userId));

            if (coin != null)
            {
                _context.Coins.Remove(coin);
                _context.SaveChanges();
                return Json(new { success = true, message = "Coin başarıyla silindi!" });
            }

            return Json(new { success = false, message = "Kayıt bulunamadı." });
        }

        [HttpPost]
        public IActionResult UpdateCoin([FromBody] Coin coin)
        {
            if (coin == null || coin.CoinId <= 0)
                return Json(new { success = false, message = "Geçersiz veri!" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Giriş yapan kullanıcı

            var existingCoin = _context.Coins
                .FirstOrDefault(x => x.CoinId == coin.CoinId && x.UserId == Convert.ToInt32(userId));

            if (existingCoin == null)
                return Json(new { success = false, message = "Coin bulunamadı!" });

            // Verileri güncelle
            existingCoin.Alis = coin.Alis;
            existingCoin.ToplamFiyat = coin.ToplamFiyat;
            existingCoin.Miktar = coin.Miktar;
            existingCoin.GuncelFiyat = coin.GuncelFiyat;
            existingCoin.KarZarar = coin.KarZarar;
            existingCoin.KzOrani = coin.KzOrani;
            existingCoin.SifiraSifirKurtarma = coin.SifiraSifirKurtarma;
            existingCoin.OlasiDurum = coin.OlasiDurum;
            existingCoin.Zirve = coin.Zirve;

            _context.SaveChanges();

            return Json(new { success = true, message = "Coin başarıyla güncellendi!" });
        }

    }
}

