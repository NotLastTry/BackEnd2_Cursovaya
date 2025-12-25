namespace AuthService.Models
{
    public class UserLoggedInEvent
    {
        public string UserId { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime LoggedInAt { get; set; } = DateTime.UtcNow;
    }
}
