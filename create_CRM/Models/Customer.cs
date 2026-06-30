using System.ComponentModel.DataAnnotations;
namespace create_CRM.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Comment { get; set; } 
        public int MasterId { get; set; }


        public Master? Master { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public DateTime FirstOrderDate { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public int TotalOrdersCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
