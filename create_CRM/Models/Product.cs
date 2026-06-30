using System.ComponentModel.DataAnnotations;
namespace create_CRM.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }=string.Empty;
        public string? Description { get; set; }
        [Required]
        [Range(0,1000000)]
        public decimal Price { get; set; }

        public string? ImagePath {  get; set; }

        [Range(0,100000)]
        public int Stock {  get; set; }

        public int MasterId { get; set; }

        public Master? Master { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public string? Materials { get; set; }  
        public string? Dimensions { get; set; } 
        public string? Category { get; set; } 
    }
}
