using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class Quest
    {
        [Key]
        public int QuestId { get; set; }

        [Required, MaxLength(150)]
        public string QuestName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        public int ExpReward { get; set; } = 0;

        public int? RewardItemId { get; set; }

        [ForeignKey("RewardItemId")]
        public Item? RewardItem { get; set; }

        [JsonIgnore]
        public ICollection<PlayerQuest> PlayerQuests { get; set; } = new List<PlayerQuest>();
    }
}
