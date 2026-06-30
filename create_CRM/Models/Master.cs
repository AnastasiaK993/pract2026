using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class Master
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string ShopName { get; set; } = string.Empty;
        public string? AboutText { get; set; }
        public string? LogoPath { get; set; }
        public string? BannerImagePath { get; set; }
        public string? ShopDescription { get; set; }
        public string? IdentityUserId { get; set; }
        public bool? IsPublished { get; set; } = false;
        public DateTime? RegisteredAt { get; set; }
        public string? ExtraStagesJson { get; set; }
        public string? VkLink { get; set; }
        public string? FacebookLink { get; set; }
        public string? InstagramLink { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        public string? PrimaryColor { get; set; }
        public string? SecondaryColor { get; set; }
        public string? FontFamily { get; set; }
        public string? HeaderBackground { get; set; }
        public string? HeaderTextColor { get; set; }
        public string? BodyBackground { get; set; }
        public string? CardBackground { get; set; }
        public string? ButtonBackground { get; set; }
        public string? ButtonTextColor { get; set; }
        public string? FooterBackground { get; set; }
        public string? FooterTextColor { get; set; }
        public string? MainText { get; set; }
        public string? SelectedTemplate { get; set; }
        public string? FooterHeight { get; set; }
        public string? BannerHeight { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}