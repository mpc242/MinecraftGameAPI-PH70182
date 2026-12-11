using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class Player
    {
        [Key]
        public int PlayerId { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string PlayerName { get; set; } = string.Empty;

        public int Health { get; set; } = 20;
        public int Hunger { get; set; } = 20;
        public int ExpPoints { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Active";

        [JsonIgnore]
        public ICollection<PlayerWorld> PlayerWorlds { get; set; } = new List<PlayerWorld>();

        [JsonIgnore]
        public ICollection<PlayerQuest> PlayerQuests { get; set; } = new List<PlayerQuest>();

        [JsonIgnore]
        public ICollection<PurchaseTransaction> PurchaseTransactions { get; set; } = new List<PurchaseTransaction>();

        [JsonIgnore]
        public ICollection<PlayerInventory> PlayerInventories { get; set; } = new List<PlayerInventory>();
    }
}
