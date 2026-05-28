using System;
using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    /// <summary>
    /// Модель читача бібліотеки
    /// </summary>
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Імя є обовязковим")]
        [Display(Name = "Імя")]
        [StringLength(50, ErrorMessage = "Імя не може бути довшим за 50 символів")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Прізвище є обовязковим")]
        [Display(Name = "Прізвище")]
        [StringLength(50, ErrorMessage = "Прізвище не може бути довшим за 50 символів")]
        public string LastName { get; set; }

        // [Phone] — перевіряє що введено правильний формат телефону
        [Required(ErrorMessage = "Телефон є обовязковим")]
        [Display(Name = "Телефон")]
        [Phone(ErrorMessage = "Введіть коректний номер телефону")]
        [StringLength(20, ErrorMessage = "Телефон не може бути довшим за 20 символів")]
        public string Phone { get; set; }

        // [EmailAddress] — перевіряє що введено правильний формат email
        [Required(ErrorMessage = "Email є обовязковим")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Введіть коректний Email")]
        [StringLength(100, ErrorMessage = "Email не може бути довшим за 100 символів")]
        public string Email { get; set; }

        // [DataType] — вказує тип даних для правильного відображення
        // [DisplayFormat] — формат відображення дати
        [Display(Name = "Дата реєстрації")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RegisteredAt { get; set; }
    }
}