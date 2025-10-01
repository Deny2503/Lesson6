using System.ComponentModel.DataAnnotations;

namespace Lesson6.Models
{
    public class Feedback
    {
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Повідомлення обов’язкове")]
        [StringLength(200, ErrorMessage = "Повідомлення не може перевищувати 200 символів")]
        public string Message { get; set; } = string.Empty;
    }
}
