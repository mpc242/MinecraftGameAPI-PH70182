using System.ComponentModel.DataAnnotations;

namespace MinecraftGameAPI.Models
{
    public class Resource
    {
        [Key]
        public int ResourceId { get; set; }

        [Required, MaxLength(100)]
        public string ResourceName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string ResourceType { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Rarity { get; set; } = "Phổ biến";

        public int StackSize { get; set; } = 64;

        [MaxLength(255)]
        public string? Description { get; set; }
    }
}
