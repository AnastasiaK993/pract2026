using System.ComponentModel.DataAnnotations;
namespace create_CRM.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Новый";

        public string? StatusHistoryJson { get; set; }


        public decimal TotalAmount { get; set; }

        public string? CustomerComment { get; set; }
        public string? MasterComment { get; set; }

        public string? DeliveryAddress { get; set; }

       
        public int CustomerId { get; set; }
        public int MasterId { get; set; }

    
        public Customer? Customer { get; set; }
        public Master? Master { get; set; }

   
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
