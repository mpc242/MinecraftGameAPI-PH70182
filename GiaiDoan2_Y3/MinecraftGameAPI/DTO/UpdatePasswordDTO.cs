using System.ComponentModel.DataAnnotations;

namespace MinecraftGameAPI.DTO
{
    public class UpdatePasswordDTO
    {
        public int? PlayerId { get; set; }
        public string? Email { get; set; }

        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}
