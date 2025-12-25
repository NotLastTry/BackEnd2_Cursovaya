using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Services
{
    public class JwtService
    {
        private readonly string _key = "THIS_IS_A_VERY_SECURE_JWT_SECRET_KEY_32_CHARS_MIN";

        public string Generate(Guid userId)
        {
            var claims = new[] { new Claim("id", userId.ToString()) };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
