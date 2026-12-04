using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentPortal.Api.Controllers;
using StudentPortal.Api.Data;
using StudentPortal.Api.DTOs;
using StudentPortal.Api.Models;
using StudentPortal.Api.Services;
using BCryptNet = BCrypt.Net.BCrypt;

namespace StudentPortal.Tests;

public class AuthControllerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITokenService> _tokens = new();

    private AuthController CreateController() => new(_users.Object, _tokens.Object);

    private static RegisterRequest ValidRegister(string designation = "Student") => new()
    {
        Name = "Amy",
        DateOfBirth = new DateTime(2000, 1, 15),
        Designation = designation,
        Email = "Amy@Test.com",
        Password = "secret1"
    };

    [Fact]
    public async Task Register_ValidRequest_Returns201_AndStoresHashedPassword()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        User? saved = null;
        _users.Setup(u => u.CreateAsync(It.IsAny<User>()))
              .Callback<User>(u => saved = u)
              .ReturnsAsync(5);
        var controller = CreateController();

        var result = await controller.Register(ValidRegister());

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(201, response.StatusCode);
        Assert.NotNull(saved);
        Assert.Equal("amy@test.com", saved!.Email);                 // email normalised
        Assert.NotEqual("secret1", saved.PasswordHash);             // never plain text
        Assert.True(BCryptNet.Verify("secret1", saved.PasswordHash));
    }

    [Fact]
    public async Task Register_InvalidDesignation_ReturnsBadRequest()
    {
        var controller = CreateController();

        var result = await controller.Register(ValidRegister(designation: "Principal"));

        Assert.IsType<BadRequestObjectResult>(result);
        _users.Verify(u => u.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Register_NullBody_ReturnsBadRequest()
    {
        var result = await CreateController().Register(null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        _users.Setup(u => u.EmailExistsAsync("amy@test.com")).ReturnsAsync(true);

        var result = await CreateController().Register(ValidRegister());

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Register_WhenDatabaseThrowsSqlException_Returns500()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>())).ThrowsAsync(SqlExceptionFactory.Create());

        var result = await CreateController().Register(ValidRegister());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var result = await CreateController().Login(new LoginRequest { Email = "nobody@test.com", Password = "x" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmailAsync("amy@test.com")).ReturnsAsync(new User
        {
            UserId = 5, Name = "Amy", Email = "amy@test.com", Designation = Roles.Student,
            PasswordHash = BCryptNet.HashPassword("secret1")
        });

        var result = await CreateController().Login(new LoginRequest { Email = "amy@test.com", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndRole()
    {
        _users.Setup(u => u.GetByEmailAsync("tina@test.com")).ReturnsAsync(new User
        {
            UserId = 2, Name = "Tina", Email = "tina@test.com", Designation = Roles.Teacher,
            PasswordHash = BCryptNet.HashPassword("secret1")
        });
        _tokens.Setup(t => t.CreateToken(It.IsAny<User>())).Returns(("jwt-token", DateTime.UtcNow.AddHours(1)));

        var result = await CreateController().Login(new LoginRequest { Email = "Tina@Test.com", Password = "secret1" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<AuthResponse>(ok.Value);
        Assert.Equal("jwt-token", body.Token);
        Assert.Equal(Roles.Teacher, body.Role);
    }

    [Fact]
    public async Task Login_EmptyPassword_ReturnsBadRequest()
    {
        var result = await CreateController().Login(new LoginRequest { Email = "a@b.com", Password = "" });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
