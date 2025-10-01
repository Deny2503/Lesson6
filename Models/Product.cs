using System.ComponentModel.DataAnnotations;

namespace Lesson6.Models
{
    public class Product
    {
        [Required(ErrorMessage = "Назва товару обов’язкова")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ціна обов’язкова")]
        [Range(1, 10000, ErrorMessage = "Ціна має бути від 1 до 10000")]
        public decimal Price { get; set; }

        [StringLength(100, ErrorMessage = "Опис не може перевищувати 100 символів")]
        public string Description { get; set; } = string.Empty;
    }
}
