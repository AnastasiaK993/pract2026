using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class VerifyCodeViewModel
    {
        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите код")]
        [Display(Name = "Код из письма")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Код должен состоять из 6 цифр")]
        public string Code { get; set; } = string.Empty;
    }
}