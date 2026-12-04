using System.Data;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Data;

/// <summary>
/// ADO.NET data access for the Courses table.
/// GetAll  -> SqlDataAdapter + DataTable (disconnected style)
/// GetById -> SqlDataReader              (connected, forward-only)
/// Create / Update / Delete -> SqlCommand with parameters
/// </summary>
public class CourseRepository : ICourseRepository
{
    private const string SelectWithTeacher =
        "SELECT c.CourseId, c.Title, c.Description, c.Credits, c.CreatedBy, u.Name AS CreatedByName, c.CreatedAt " +
        "FROM dbo.Courses c LEFT JOIN dbo.Users u ON u.UserId = c.CreatedBy ";

    private readonly string _connectionString;

    public CourseRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing in appsettings.json.");
    }

    public async Task<List<Course>> GetAllAsync()
    {
        var table = new DataTable();

        await using var connection = new SqlConnection(_connectionString);
        using var adapter = new SqlDataAdapter(SelectWithTeacher + "ORDER BY c.CourseId", connection);
        await Task.Run(() => adapter.Fill(table));   // the adapter opens and closes the connection itself

        var courses = new List<Course>();
        foreach (DataRow row in table.Rows)
        {
            courses.Add(new Course
            {
                CourseId = (int)row["CourseId"],
                Title = (string)row["Title"],
                Description = row["Description"] == DBNull.Value ? null : (string)row["Description"],
                Credits = (int)row["Credits"],
                CreatedBy = row["CreatedBy"] == DBNull.Value ? null : (int)row["CreatedBy"],
                CreatedByName = row["CreatedByName"] == DBNull.Value ? null : (string)row["CreatedByName"],
                CreatedAt = (DateTime)row["CreatedAt"]
            });
        }
        return courses;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(SelectWithTeacher + "WHERE c.CourseId = @CourseId", connection);
        command.Parameters.Add("@CourseId", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new Course
        {
            CourseId = reader.GetInt32(0),
            Title = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            Credits = reader.GetInt32(3),
            CreatedBy = reader.IsDBNull(4) ? null : reader.GetInt32(4),
            CreatedByName = reader.IsDBNull(5) ? null : reader.GetString(5),
            CreatedAt = reader.GetDateTime(6)
        };
    }

    public async Task<int> CreateAsync(Course course)
    {
        const string sql =
            "INSERT INTO dbo.Courses (Title, Description, Credits, CreatedBy) " +
            "OUTPUT INSERTED.CourseId " +
            "VALUES (@Title, @Description, @Credits, @CreatedBy)";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)course.CreatedBy ?? DBNull.Value;

        await connection.OpenAsync();
        return (int)(await command.ExecuteScalarAsync() ?? 0);
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        const string sql =
            "UPDATE dbo.Courses SET Title = @Title, Description = @Description, Credits = @Credits " +
            "WHERE CourseId = @CourseId";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;
        command.Parameters.Add("@CourseId", SqlDbType.Int).Value = course.CourseId;

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Courses WHERE CourseId = @CourseId";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@CourseId", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }
}
