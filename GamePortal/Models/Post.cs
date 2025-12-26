using System.ComponentModel.DataAnnotations;

namespace GamePortal.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Заголовок обов'язковий")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Заголовок має бути від 5 до 100 символів")]
        [Display(Name = "Заголовок")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Текст не може бути порожнім")]
        [Display(Name = "Зміст")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "URL зображення")]
        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Категорія")]
        public string? Category { get; set; }

        [Display(Name = "Перегляди")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "Дата створення")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}