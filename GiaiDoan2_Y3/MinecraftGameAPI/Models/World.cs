using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class World
    {
        [Key]
        public int WorldId { get; set; }

        [Required, MaxLength(100)]
        public string WorldName { get; set; } = string.Empty;

        public int GameModeId { get; set; }

        [Required, MaxLength(50)]
        public string Seed { get; set; } = "0";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("GameModeId")]
        public GameMode? GameMode { get; set; }

        [JsonIgnore]
        public ICollection<PlayerWorld> PlayerWorlds { get; set; } = new List<PlayerWorld>();
    }
}
