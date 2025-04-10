using System.ComponentModel.DataAnnotations;

namespace CoinCalculator.Models
{
    public class User
    {
        public int UserId { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur")]
        public string Ad { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur")]
        public string Soyad { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
        [MaxLength(450, ErrorMessage = "Parola en fazla 450 karakter olabilir.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*.?&])[A-Za-z\d@$!%*.?&]{6,}$",
        ErrorMessage = "Parola en az bir büyük harf, bir küçük harf, bir rakam ve bir özel karakter içermelidir.")]
        public string Parola { get; set; }
    }
}
