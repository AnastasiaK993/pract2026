using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class OrderEditViewModel
    {
        public int OrderId { get; set; }

        [Required]
        [Display(Name = "ФИО клиента")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email клиента")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Телефон клиента")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Display(Name = "Комментарий")]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Статус")]
        public string Status { get; set; } = "Новый";

        public List<OrderHistoryEntry> StatusHistory { get; set; } = new List<OrderHistoryEntry>();
        public List<OrderItemEditViewModel> OrderItems { get; set; } = new List<OrderItemEditViewModel>();
    }

    public class OrderItemEditViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}