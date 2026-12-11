using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MinecraftGameAPI.Models
{
    public class GameMode
    {
        [Key]
        public int GameModeId { get; set; }

        [Required, MaxLength(50)]
        public string ModeName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<World> Worlds { get; set; } = new List<World>();
    }
}
