using System;
using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    /// <summary>
    /// Модель видачі книги
    /// </summary>
    public class Loan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Оберіть книгу")]
        [Display(Name = "Книга")]
        public int BookId { get; set; }

        // Навігаційна властивість — завантажує повний обєкт книги
        [Display(Name = "Книга")]
        public virtual Book Book { get; set; }

        [Required(ErrorMessage = "Оберіть читача")]
        [Display(Name = "Читач")]
        public int MemberId { get; set; }

        // Навігаційна властивість — завантажує повний обєкт читача
        [Display(Name = "Читач")]
        public virtual Member Member { get; set; }

        [Display(Name = "Дата видачі")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime LoanDate { get; set; }

        [Display(Name = "Повернути до")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Дата повернення")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "Повернуто")]
        public bool IsReturned { get; set; }
    }
}