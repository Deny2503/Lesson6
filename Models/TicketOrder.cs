using System.ComponentModel.DataAnnotations;

namespace Lesson6.Models
{
    public class TicketOrder
    {
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата події обов’язкова")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Кількість квитків обов’язкова")]
        [Range(1, 10, ErrorMessage = "Можна замовити від 1 до 10 квитків")]
        public int TicketsCount { get; set; }
    }
}
