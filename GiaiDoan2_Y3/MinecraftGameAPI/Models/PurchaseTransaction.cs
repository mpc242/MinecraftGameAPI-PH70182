using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftGameAPI.Models
{
    public class PurchaseTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int PlayerId { get; set; }
        public int ItemId { get; set; }
        public int ExpSpent { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [MaxLength(255)]
        public string? Notes { get; set; }

        [ForeignKey("PlayerId")]
        public Player? Player { get; set; }

        [ForeignKey("ItemId")]
        public Item? Item { get; set; }
    }
}
