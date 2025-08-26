using ExpenseTracker.Models;
using ExpenseTracker.Data;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // Endpoint para login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            var passwordHash = HashPassword(login.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.email == login.Email && u.passwordHash == passwordHash);

            if (user == null)
                return Unauthorized("Invalid credentials");

            // Crear un token JWT
            var token = GenerateJwtToken(user);

            return Ok(new { Token = token });
        }

        // Método para generar el token JWT
        private string GenerateJwtToken(Users user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.userId.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("zYtkUJQRZ9I1u1Q+i8rD5z2eoG4plxZLqitv8M+a/V8="));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "yourIssuer",
                audience: "yourAudience",
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Método para hashear la contraseña (igual que en el registro)
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
