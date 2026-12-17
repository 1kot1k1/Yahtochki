using System.Collections.Generic; // Важно для работы List
using System.ComponentModel.DataAnnotations;

namespace AzureYachts.Models
{
    public class Yacht
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;

        [Display(Name = "Главное фото (Обложка)")]
        public string ImageUrl { get; set; } = string.Empty;

        // === ГЛАВНОЕ ИЗМЕНЕНИЕ ===
        // Список дополнительных фотографий
        public List<YachtImage> Images { get; set; } = new List<YachtImage>();
        // ==========================

        public string Description { get; set; } = string.Empty;
        public string Length { get; set; } = string.Empty;
        public string Cabins { get; set; } = string.Empty;
        public string Speed { get; set; } = string.Empty;
    }
}
