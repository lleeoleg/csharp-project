using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Csharp_project.Models
{
    public class Rating
    {
        public int Id { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Оценка")]
        public int Value { get; set; }

        [Display(Name = "Дата оценки")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Внешний ключ для пользователя (может быть null если пользователь удален)
        public int? UserId { get; set; }
        public virtual User? User { get; set; }

        // Внешний ключ для произведения
        public int WorkId { get; set; }
        public virtual Work Work { get; set; } = null!;
    }
}

