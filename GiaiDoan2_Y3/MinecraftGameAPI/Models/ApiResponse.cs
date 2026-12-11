namespace MinecraftGameAPI.Models
{
    public class ApiResponse
    {
        public bool IsSuccess { get; set; } = true;
        public string Notification { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
