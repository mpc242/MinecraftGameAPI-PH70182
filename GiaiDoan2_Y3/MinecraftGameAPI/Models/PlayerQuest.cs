using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftGameAPI.Models
{
    public class PlayerQuest
    {
        [Key]
        public int PlayerQuestId { get; set; }

        public int PlayerId { get; set; }
        public int QuestId { get; set; }

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Completed";

        public DateTime CompletedDate { get; set; } = DateTime.Now;

        [ForeignKey("PlayerId")]
        public Player? Player { get; set; }

        [ForeignKey("QuestId")]
        public Quest? Quest { get; set; }
    }
}
