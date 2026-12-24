using WebAPI.Models;
using WebAPI.Validation;

namespace WebAPI.Dtos
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        [NoWhitespace]
        public string Username { get; set; }
        [ValidEmailAddress]
        public string EmailAddress { get; set; }
        public string? PhotoUrl { get; set; }
        public string? PasswordHash { get; set; }  // In a real application, avoid exposing password hashes in DTOs
        public RoleRank RoleRank { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
