using System.ComponentModel.DataAnnotations;

namespace Lesson6.Models
{
    public class User
    {
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обов’язковий")]
        [MinLength(6, ErrorMessage = "Пароль має бути щонайменше 6 символів")]
        public string Password { get; set; } = string.Empty;
    }
}
