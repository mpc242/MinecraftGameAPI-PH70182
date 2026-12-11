using System.ComponentModel.DataAnnotations;

namespace MinecraftGameAPI.DTO
{
    public class AddItemDTO
    {
        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        public int ItemTypeId { get; set; }

        public string Version { get; set; } = "v1.0";
        public string? ImageUrl { get; set; }

        [Range(0, int.MaxValue)]
        public int ExpCost { get; set; }

        public string? Description { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
