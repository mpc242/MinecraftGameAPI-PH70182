using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class ItemType
    {
        [Key]
        public int ItemTypeId { get; set; }

        [Required, MaxLength(50)]
        public string TypeName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
