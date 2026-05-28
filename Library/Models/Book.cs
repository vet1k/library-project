using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    /// <summary>
    /// Модель книги в бібліотеці
    /// </summary>
    public class Book
    {
        public int Id { get; set; }

        // [Required] — поле обовязкове для заповнення (валідація)
        // [Display] — підпис поля у формі (анотаційні дані)
        // [StringLength] — обмеження довжини рядка (метадані)
        [Required(ErrorMessage = "Назва книги є обовязковою")]
        [Display(Name = "Назва книги")]
        [StringLength(200, ErrorMessage = "Назва не може бути довшою за 200 символів")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Автор книги є обовязковим")]
        [Display(Name = "Автор")]
        [StringLength(100, ErrorMessage = "Імя автора не може бути довшим за 100 символів")]
        public string Author { get; set; }

        // [Range] — обмеження діапазону числа (валідація)
        [Required(ErrorMessage = "Рік видання є обовязковим")]
        [Display(Name = "Рік видання")]
        [Range(1000, 2025, ErrorMessage = "Рік має бути між 1000 та 2025")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Жанр є обовязковим")]
        [Display(Name = "Жанр")]
        [StringLength(50, ErrorMessage = "Жанр не може бути довшим за 50 символів")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Кількість копій є обовязковою")]
        [Display(Name = "Доступно копій")]
        [Range(0, 1000, ErrorMessage = "Кількість копій має бути між 0 та 1000")]
        public int AvailableCopies { get; set; }
    }
}