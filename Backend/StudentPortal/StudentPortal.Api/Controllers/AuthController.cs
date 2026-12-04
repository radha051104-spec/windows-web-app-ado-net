using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Data;
using StudentPortal.Api.DTOs;
using StudentPortal.Api.Models;
using StudentPortal.Api.Services;
using BCryptNet = BCrypt.Net.BCrypt;

namespace StudentPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthController(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest? request)
    {
        if (request is null)
            return BadRequest(new { message = "Request body is required." });

        var designation = Roles.Normalize(request.Designation);
        if (designation is null)
            return BadRequest(new { message = "Designation must be Teacher or Student." });

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Name and email are required." });

        if (request.DateOfBirth.Date >= DateTime.Today)
            return BadRequest(new { message = "Date of birth must be in the past." });

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return BadRequest(new { message = "Password must be at least 6 characters." });

        try
        {
            var email = request.Email.Trim().ToLowerInvariant();
            if (await _users.EmailExistsAsync(email))
                return Conflict(new { message = "An account with this email already exists." });

            var user = new User
            {
                Name = request.Name.Trim(),
                DateOfBirth = request.DateOfBirth.Date,
                Designation = designation,
                Email = email,
                PasswordHash = BCryptNet.HashPassword(request.Password)   // never store the plain password
            };
            user.UserId = await _users.CreateAsync(user);

            return StatusCode(StatusCodes.Status201Created,
                new { message = "Registration successful.", userId = user.UserId });
        }
        catch (SqlException)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "A database error occurred." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Email and password are required." });

        try
        {
            var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user is null || !BCryptNet.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            var (token, expiresAt) = _tokens.CreateToken(user);
            return Ok(new AuthResponse
            {
                Token = token,
                Name = user.Name,
                Email = user.Email,
                Role = user.Designation,
                ExpiresAt = expiresAt
            });
        }
        catch (SqlException)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "A database error occurred." });
        }
    }
}
