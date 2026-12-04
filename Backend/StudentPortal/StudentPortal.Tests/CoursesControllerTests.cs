using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentPortal.Api.Controllers;
using StudentPortal.Api.Data;
using StudentPortal.Api.DTOs;
using StudentPortal.Api.Models;

namespace StudentPortal.Tests;

public class CoursesControllerTests
{
    // The ADO.NET data access layer is replaced by a Moq mock, so no database is touched.
    private readonly Mock<ICourseRepository> _repo = new();

    private CoursesController CreateController(int teacherId = 7)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim("sub", teacherId.ToString()),
            new Claim("role", Roles.Teacher)
        }, "TestAuth");

        return new CoursesController(_repo.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            }
        };
    }

    // ---------- Read ----------

    [Fact]
    public async Task GetAll_ReturnsOkWithAllCourses()
    {
        // Arrange
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>
        {
            new() { CourseId = 1, Title = "Maths", Credits = 4 },
            new() { CourseId = 2, Title = "Physics", Credits = 3 }
        });
        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var courses = Assert.IsAssignableFrom<List<Course>>(ok.Value);
        Assert.Equal(2, courses.Count);
    }

    [Fact]
    public async Task GetById_ExistingCourse_ReturnsOk()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Course { CourseId = 1, Title = "Maths", Credits = 4 });
        var controller = CreateController();

        var result = await controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Maths", ((Course)ok.Value!).Title);
    }

    [Fact]
    public async Task GetById_MissingCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);
        var controller = CreateController();

        var result = await controller.GetById(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetAll_WhenDatabaseFails_Returns500()
    {
        _repo.Setup(r => r.GetAllAsync()).ThrowsAsync(SqlExceptionFactory.Create());
        var controller = CreateController();

        var result = await controller.GetAll();

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, error.StatusCode);
    }

    // ---------- Create ----------

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedAndStoresTeacherId()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(10);
        var controller = CreateController(teacherId: 7);

        var result = await controller.Create(new CourseRequest { Title = "  Chemistry ", Description = "Basics", Credits = 3 });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(10, ((Course)created.Value!).CourseId);
        _repo.Verify(r => r.CreateAsync(It.Is<Course>(c =>
            c.Title == "Chemistry" && c.Credits == 3 && c.CreatedBy == 7)), Times.Once);
    }

    [Fact]
    public async Task Create_NullRequest_ReturnsBadRequest_AndNeverCallsDatabase()
    {
        var controller = CreateController();

        var result = await controller.Create(null);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(11)]
    public async Task Create_CreditsOutOfRange_ReturnsBadRequest(int credits)
    {
        var controller = CreateController();

        var result = await controller.Create(new CourseRequest { Title = "Maths", Credits = credits });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankTitle_ReturnsBadRequest(string title)
    {
        var controller = CreateController();

        var result = await controller.Create(new CourseRequest { Title = title, Credits = 3 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_WhenDatabaseThrowsSqlException_Returns500()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ThrowsAsync(SqlExceptionFactory.Create());
        var controller = CreateController();

        var result = await controller.Create(new CourseRequest { Title = "Maths", Credits = 3 });

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, error.StatusCode);
    }

    // ---------- Update ----------

    [Fact]
    public async Task Update_ExistingCourse_ReturnsOk()
    {
        _repo.Setup(r => r.UpdateAsync(It.Is<Course>(c => c.CourseId == 1))).ReturnsAsync(true);
        var controller = CreateController();

        var result = await controller.Update(1, new CourseRequest { Title = "Maths II", Credits = 4 });

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_MissingCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(false);
        var controller = CreateController();

        var result = await controller.Update(99, new CourseRequest { Title = "Ghost", Credits = 2 });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- Delete ----------

    [Fact]
    public async Task Delete_ExistingCourse_ReturnsNoContent()
    {
        _repo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        var controller = CreateController();

        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_MissingCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);
        var controller = CreateController();

        var result = await controller.Delete(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WhenDatabaseThrowsSqlException_Returns500()
    {
        _repo.Setup(r => r.DeleteAsync(It.IsAny<int>())).ThrowsAsync(SqlExceptionFactory.Create());
        var controller = CreateController();

        var result = await controller.Delete(1);

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, error.StatusCode);
    }

    // ---------- Role-based access (Student = read only, Teacher = CRUD) ----------

    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_AreRestrictedToTeachers(string actionName)
    {
        var method = typeof(CoursesController).GetMethod(actionName)!;
        var attribute = method.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false)
            .Cast<AuthorizeAttribute>().Single();

        Assert.Equal(Roles.Teacher, attribute.Roles);
    }

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_HaveNoExtraRoleRestriction_SoStudentsCanRead(string actionName)
    {
        var method = typeof(CoursesController).GetMethod(actionName)!;
        Assert.Empty(method.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false));

        // The controller itself still requires a logged-in user (any role)
        var classAttribute = typeof(CoursesController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false)
            .Cast<AuthorizeAttribute>().Single();
        Assert.True(string.IsNullOrEmpty(classAttribute.Roles));
    }
}
