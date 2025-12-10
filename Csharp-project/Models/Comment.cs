using System.ComponentModel.DataAnnotations;

namespace Csharp_project.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Текст комментария")]
        [StringLength(1000)]
        public string Text { get; set; } = string.Empty;

        [Display(Name = "Дата создания")]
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

