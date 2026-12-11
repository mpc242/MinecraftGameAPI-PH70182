using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; }

        [Required, MaxLength(150)]
        public string ItemName { get; set; } = string.Empty;

        public int ItemTypeId { get; set; }

        [Required, MaxLength(50)]
        public string Version { get; set; } = "v1.0";

        [MaxLength(255)]
        public string? ImageUrl { get; set; }

        public int ExpCost { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        public bool IsAvailable { get; set; } = true;

        [ForeignKey("ItemTypeId")]
        public ItemType? ItemType { get; set; }

        [JsonIgnore]
        public ICollection<Quest> Quests { get; set; } = new List<Quest>();

        [JsonIgnore]
        public ICollection<PurchaseTransaction> PurchaseTransactions { get; set; } = new List<PurchaseTransaction>();

        [JsonIgnore]
        public ICollection<PlayerInventory> PlayerInventories { get; set; } = new List<PlayerInventory>();
    }
}
