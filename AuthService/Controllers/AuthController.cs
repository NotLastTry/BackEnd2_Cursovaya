using AuthService.Data;
using AuthService.Messaging;
using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _db;
        private readonly JwtService _jwt;
        private readonly RabbitPublisher _publisher;

        public AuthController(AuthDbContext db, JwtService jwt, RabbitPublisher publisher)
        {
            _db = db;
            _jwt = jwt;
            _publisher = publisher;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Email and password required");

            if (_db.Users.Any(u => u.Email == request.Email))
                return BadRequest("User already exists");

            var user = new User
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            // -------------------------------
            // Публикация события регистрации
            var evt = new UserRegisteredEvent
            {
                UserId = user.Id.ToString(),
                Email = user.Email,
                RegisteredAt = DateTime.UtcNow
            };
            _publisher.Publish(evt);
            // -------------------------------

            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _jwt.Generate(user.Id);

            // -------------------------------
            // Публикация события успешного входа
            var evt = new UserLoggedInEvent
            {
                UserId = user.Id.ToString(),
                Email = user.Email,
                LoggedInAt = DateTime.UtcNow
            };
            _publisher.Publish(evt);
            // -------------------------------

            return Ok(new { token });
        }
    }
}
