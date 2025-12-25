namespace AuthService.Models
{
    public class UserRegisteredEvent
    {
        public string UserId { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
