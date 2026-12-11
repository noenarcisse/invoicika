using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Dtos;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "Employee, Admin")]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _env;
        public UsersController(IUserService userService, IWebHostEnvironment env)
        {
            _userService = userService;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            var userDtos = users.Select(u => MapToUserDto(u)).ToList();
            return Ok(userDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userDto = MapToUserDto(user);
            return Ok(userDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
        {
            if (await UsernameExists(userDto.Username))
            {
                return BadRequest("Username already exists");
            }

            var user = MapToUser(userDto);
            await _userService.AddUserAsync(user);
            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, userDto);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromForm] UserDto userDto, [FromForm] IFormFile? photo)
        {
            // Check if the provided ID matches the DTO's UserId
            if (id != userDto.UserId)
            {
                return BadRequest("User ID mismatch");
            }

            // Ensure the username remains unique, excluding the current user
            if (await UsernameExists(userDto.Username, id))
            {
                return BadRequest("Username already exists");
            }

            var target = await _userService.GetUserByIdAsync(id);
            if (target == null)
            {
                return NotFound();
            }

            var isAdmin = User.FindFirstValue(ClaimTypes.Role) == RoleRank.Admin.ToString();
            var hasCallerId = Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var callerGuid);
            var isSelf = hasCallerId && callerGuid == id;

            // An employee can only update their own profile
            if (!isAdmin && !isSelf)
            {
                return Forbid();
            }

            // Nobody can update another admin's profile
            if (target.RoleRank >= RoleRank.Admin && !isSelf)
            {
                return Forbid();
            }

            // Only an admin can change a user's role
            if (!isAdmin && userDto.RoleRank != target.RoleRank)
            {
                return Forbid();
            }

            if (photo != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + photo.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(fileStream);
                }
                userDto.PhotoUrl = "/uploads/" + uniqueFileName;
            }
            // Map the UserDto to a User model
            var user = MapToUser(userDto);

            // Call the service to update the user with conditional PasswordHash handling
            await _userService.UpdateUserAsync(id, userDto);

            return NoContent();
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var target = await _userService.GetUserByIdAsync(id);
            if (target == null)
            {
                return NotFound();
            }

            if (target.RoleRank >= RoleRank.Admin)
            {
                return Forbid();
            }

            await _userService.DeleteUserAsync(id);
            return NoContent();
        }

        // Mapping from User to UserDto
        private UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                EmailAddress = user.EmailAddress,
                PhotoUrl = user.PhotoUrl,
                PasswordHash = user.PasswordHash,
                RoleRank = user.RoleRank,
                CreationDate = user.CreationDate,
                UpdateDate = user.UpdateDate
            };
        }

        // Mapping from UserDto to User
        private User MapToUser(UserDto userDto)
        {
            return new User
            {
                UserId = userDto.UserId,
                Username = userDto.Username,
                EmailAddress = userDto.EmailAddress,
                PhotoUrl = userDto.PhotoUrl,
                PasswordHash = userDto.PasswordHash,  // Make sure to handle password securely
                RoleRank = userDto.RoleRank,
                CreationDate = userDto.CreationDate ?? DateTime.UtcNow,
                UpdateDate = userDto.UpdateDate
            };
        }

        // Check if username already exists
        private async Task<bool> UsernameExists(string username, Guid? userId = null)
        {
            var existingUsers = await _userService.GetAllUsersAsync();
            if (userId.HasValue)
            {
                return existingUsers.Any(u => u.Username == username && u.UserId != userId.Value);
            }

            return existingUsers.Any(u => u.Username == username);
        }
    }
}
