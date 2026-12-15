# CoinCalculator: Kripto Portföy ve Kâr/Zarar Hesaplayıcı

Kullanıcıların aldıkları coinleri kaydedip güncel fiyata göre kâr/zarar ve oranını takip edebildiği, JWT ile giriş yapılan bir ASP.NET Core MVC uygulaması.

## Özellikler

- Kayıt ol / giriş yap (şifreler hash'lenerek saklanır)
- **JWT** tabanlı kimlik doğrulama (token, cookie üzerinden taşınır)
- Coin ekleme: adı, alış fiyatı, miktar, toplam fiyat
- Güncel fiyata göre **kâr/zarar** ve **K/Z oranı** hesaplama
- Her kullanıcı sadece kendi coinlerini görür

## Teknolojiler

.NET 8 · ASP.NET Core MVC · Entity Framework Core (SQLite) · JWT Bearer · BCrypt · Newtonsoft.Json

## Kurulum

1. Depoyu klonla: `git clone https://github.com/Mehmet4602can/CoinCalculator.git`
2. JWT imzalama anahtarını koda yazma, **user-secrets** ile kaydet (en az 32 karakter):

```bash
cd CoinCalculator
dotnet user-secrets set "Token:Key" "en-az-32-karakterlik-uzun-ve-gizli-bir-anahtar"
dotnet ef database update   # veritabanını oluşturur
dotnet run
```

> Not: `appsettings.json` içindeki `Token:Key` bilerek boş bırakılmıştır. Anahtar ayarlanmazsa uygulama açılışta ne yapman gerektiğini söyleyen bir hata verir.

## Proje yapısı

- `Controllers/`: `LoginController`, `SigninController`, `CoinController`
- `Models/`: `User`, `Coin`, `Token`, `ResetToken`, `AppDbContext`
- `TokenHandler/`: JWT üretimi
- `Migrations/`: EF Core migration'ları
