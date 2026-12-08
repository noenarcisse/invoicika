using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebAPI.Data;
using WebAPI.Dtos;
using WebAPI.Models;

namespace WebAPI.Services
{
    public interface IAuthService
    {
        Task<User> SignupAsync(SignupDto signupDto);
        Task<string> LoginAsync(LoginDto loginDto);
        Task<string> RefreshAsync(Guid userId);
    }

    public class AuthService : IAuthService
    {
        private readonly InvoicikaDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(InvoicikaDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<User> SignupAsync(SignupDto signupDto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == signupDto.Username);
            if (existingUser != null)
            {
                throw new UserAlreadyExistsException("Username already exists.");
            }

            if (await _context.Users.AnyAsync(u => u.EmailAddress == signupDto.EmailAddress))
            {
                throw new UserAlreadyExistsException("Email already exists.");
            }

            var newUser = new User
            {
                Username = signupDto.Username,
                EmailAddress = signupDto.EmailAddress,
                PasswordHash = HashPassword(signupDto.Password),
                RoleRank = RoleRank.Unactive,
                CreationDate = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Users_EmailAddress" })
            {
                throw new UserAlreadyExistsException("Email already exists.", ex);
            }

            return newUser;
        }

        public async Task<string> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == loginDto.Username && u.PasswordHash == HashPassword(loginDto.Password));

            if (user == null)
            {
                throw new ArgumentException("Invalid username or password.");
            }

            return GenerateJwtToken(user);
        }

        public async Task<string> RefreshAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            return GenerateJwtToken(user);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Role, user.RoleRank.ToString())
        }),
                Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpireHours"])),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

    }
}
