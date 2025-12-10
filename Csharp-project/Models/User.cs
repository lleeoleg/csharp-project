using System.ComponentModel.DataAnnotations;

namespace Csharp_project.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Логин")]
        public string Login { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } = false; // Для мягкого удаления

        // Навигационные свойства
        public virtual ICollection<Work> Works { get; set; } = new List<Work>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}

