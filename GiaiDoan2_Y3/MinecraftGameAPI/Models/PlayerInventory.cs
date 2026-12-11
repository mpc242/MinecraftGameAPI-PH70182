using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftGameAPI.Models
{
    public class PlayerInventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int PlayerId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime AcquiredDate { get; set; } = DateTime.Now;

        [Required, MaxLength(50)]
        public string AcquiredSource { get; set; } = "StorePurchase";

        [ForeignKey("PlayerId")]
        public Player? Player { get; set; }

        [ForeignKey("ItemId")]
        public Item? Item { get; set; }
    }
}
