using System.ComponentModel.DataAnnotations;

namespace create_CRM.Models
{
    public class ShopSettingsViewModel
    {
        [Required(ErrorMessage = "Введите название магазина")]
        [Display(Name = "Название магазина")]
        public string ShopName { get; set; } = string.Empty;

        [Display(Name = "Описание магазина")]
        public string? ShopDescription { get; set; }

        [Display(Name = "О мастере")]
        public string? AboutText { get; set; }

        [Display(Name = "Путь к логотипу")]
        public string? LogoPath { get; set; }

        [Display(Name = "Путь к баннеру")]
        public string? BannerImagePath { get; set; }

        [Display(Name = "Основной цвет")]
        public string PrimaryColor { get; set; } = "#0d6efd";

        [Display(Name = "Вторичный цвет")]
        public string SecondaryColor { get; set; } = "#6c757d";

        [Display(Name = "Шрифт")]
        public string FontFamily { get; set; } = "Inter";

        [Display(Name = "Цвет фона шапки")]
        public string HeaderBackground { get; set; } = "#0d6efd";

        [Display(Name = "Цвет текста шапки")]
        public string HeaderTextColor { get; set; } = "#ffffff";

        [Display(Name = "Цвет фона страницы")]
        public string BodyBackground { get; set; } = "#f8f9fa";

        [Display(Name = "Цвет карточек")]
        public string CardBackground { get; set; } = "#ffffff";

        [Display(Name = "Цвет кнопок")]
        public string ButtonBackground { get; set; } = "#0d6efd";

        [Display(Name = "Цвет текста кнопок")]
        public string ButtonTextColor { get; set; } = "#ffffff";

        [Display(Name = "Цвет фона подвала")]
        public string FooterBackground { get; set; } = "#212529";

        [Display(Name = "Цвет текста подвала")]
        public string FooterTextColor { get; set; } = "#dee2e6";

        [Display(Name = "Цвет основного текста")]
        public string MainText { get; set; } = "#212529";

        [Display(Name = "Опубликован")]
        public bool IsPublished { get; set; }

        [Display(Name = "Выбранный шаблон")]
        public string? SelectedTemplate { get; set; } = "custom";

        [Display(Name = "Высота подвала")]
        public string? FooterHeight { get; set; } = "auto";

        [Display(Name = "Высота баннера")]
        public string? BannerHeight { get; set; } = "300px";

        public List<TemplateInfo> Templates { get; set; } = new List<TemplateInfo>();
    }

    public class TemplateInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PreviewColor { get; set; } = "#0d6efd";
        public string PreviewBg { get; set; } = "#ffffff";
    }
}