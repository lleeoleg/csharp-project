using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Csharp_project.Models
{
    public enum Genre
    {
        [Display(Name = "Фантастика")]
        Fantasy,
        [Display(Name = "Детектив")]
        Detective,
        [Display(Name = "Триллер")]
        Thriller,
        [Display(Name = "История")]
        History,
        [Display(Name = "Роман")]
        Romance,
        [Display(Name = "Драма")]
        Drama,
        [Display(Name = "Комедия")]
        Comedy
    }

    public class Work
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Название")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Жанр")]
        public Genre Genre { get; set; }

        [Required]
        [Display(Name = "Содержание")]
        [Column(TypeName = "ntext")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Дата публикации")]
        [DataType(DataType.DateTime)]
        public DateTime PublicationDate { get; set; } = DateTime.Now;

        [Display(Name = "Рейтинг")]
        [Range(0, 100)]
        public double Rating { get; set; } = 0;

        // Внешний ключ для автора
        public int? AuthorId { get; set; }
        public virtual User? Author { get; set; }

        // Навигационные свойства
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}

