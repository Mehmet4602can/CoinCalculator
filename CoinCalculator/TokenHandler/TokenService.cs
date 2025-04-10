using CoinCalculator.Models;

namespace CoinCalculator.TokenHandler
{
    public class TokenService
    {
        private readonly AppDbContext _context;

        public TokenService(AppDbContext context)
        {
            _context = context;
        }

        public void SaveResetToken(string email, string token, DateTime expiration)
        {
            // Token'ı kaydet
            var resetToken = new ResetToken
            {
                Email = email,
                Token = token,
                Expiration = expiration
            };

            _context.ResetToken.Add(resetToken);
            _context.SaveChanges();
        }

        public string GetEmailByResetToken(string token)
        {
            var resetToken = _context.ResetToken.FirstOrDefault(rt => rt.Token == token && rt.Expiration > DateTime.UtcNow);
            return resetToken?.Email;
        }

        public void DeleteResetToken(string token)
        {
            var resetToken = _context.ResetToken.FirstOrDefault(rt => rt.Token == token);
            if (resetToken != null)
            {
                _context.ResetToken.Remove(resetToken);
                _context.SaveChanges();
            }
        }
    }
}
