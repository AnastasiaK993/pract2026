using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class PasswordResetCode
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty; 

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsUsed { get; set; } = false;

        public bool IsExpired => DateTime.Now > CreatedAt.AddMinutes(15);
    }
}