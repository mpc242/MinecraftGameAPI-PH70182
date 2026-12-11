using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftGameAPI.Models
{
    public class PlayerWorld
    {
        [Key]
        public int PlayerWorldId { get; set; }

        public int PlayerId { get; set; }
        public int WorldId { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.Now;
        public DateTime LastPlayed { get; set; } = DateTime.Now;

        [ForeignKey("PlayerId")]
        public Player? Player { get; set; }

        [ForeignKey("WorldId")]
        public World? World { get; set; }
    }
}
