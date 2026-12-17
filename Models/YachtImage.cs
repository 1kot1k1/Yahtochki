using System.ComponentModel.DataAnnotations; // Для валидации
using System.Text.Json.Serialization;      // Чтобы не зацикливало при работе с API

namespace AzureYachts.Models
{
    public class YachtImage
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ссылка на фото")]
        public string Url { get; set; } = string.Empty;

        // --- Связь с Яхтой ---
        public int YachtId { get; set; } // Ссылка на ID яхты

        [JsonIgnore] // Это нужно, чтобы админка не ломалась
        public Yacht? Yacht { get; set; }
    }
}
