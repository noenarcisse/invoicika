using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAPI.Dtos;
using WebAPI.Services;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] SignupDto signupDto)
    {
        try
        {
            if (signupDto == null)
            {
                return BadRequest("Signup data is required.");
            }

            if (string.IsNullOrEmpty(signupDto.Username) || string.IsNullOrEmpty(signupDto.EmailAddress) || string.IsNullOrEmpty(signupDto.Password))
            {
                return BadRequest("Username, email, and password are required.");
            }

            var user = await _authService.SignupAsync(signupDto);
            return CreatedAtAction(nameof(Signup), new { id = user.UserId }, user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (UserAlreadyExistsException ex)
        {
            return Conflict(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            if (loginDto == null)
            {
                return BadRequest("Login data is required.");
            }

            if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest("Username and password are required.");
            }

            var token = await _authService.LoginAsync(loginDto);
            return Ok(new { Token = token });
        }
        catch (ArgumentException ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("refresh")]
    [Authorize]
    public async Task<IActionResult> Refresh()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("Invalid token.");
        }

        try
        {
            var token = await _authService.RefreshAsync(userId);
            return Ok(new { Token = token });
        }
        catch (KeyNotFoundException)
        {
            return Unauthorized("User not found.");
        }
    }
}
