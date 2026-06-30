using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class ProfileEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ваше имя")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Некорректный телефон")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Ссылка на ВКонтакте")]
        public string VkLink { get; set; } = string.Empty;
    }
}