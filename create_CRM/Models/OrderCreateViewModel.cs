using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class OrderCreateViewModel
    {
        [Required(ErrorMessage = "Введите ФИО клиента")]
        [Display(Name = "ФИО клиента")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email клиента")]
        [EmailAddress]
        [Display(Name = "Email клиента")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите телефон клиента")]
        [Phone]
        [Display(Name = "Телефон клиента")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Display(Name = "Комментарий")]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Статус")]
        public string Status { get; set; } = "Новый";

        public List<OrderProductSelection> SelectedProducts { get; set; } = new List<OrderProductSelection>();
    }

    public class OrderProductSelection
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}