namespace create_CRM.Models
{
    public class ProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string VkLink { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string AboutText { get; set; } = string.Empty;
        public string LogoPath { get; set; } = string.Empty;
    }
}