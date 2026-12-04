using System.Data;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Data;

/// <summary>ADO.NET data access for the Users table (parameterized SQL, no ORM).</summary>
public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing in appsettings.json.");
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql =
            "SELECT UserId, Name, DateOfBirth, Designation, Email, PasswordHash " +
            "FROM dbo.Users WHERE Email = @Email";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();   // SqlDataReader: forward-only, read-only
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new User
        {
            UserId = reader.GetInt32(0),
            Name = reader.GetString(1),
            DateOfBirth = reader.GetDateTime(2),
            Designation = reader.GetString(3),
            Email = reader.GetString(4),
            PasswordHash = reader.GetString(5)
        };
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

        await connection.OpenAsync();
        var count = (int)(await command.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql =
            "INSERT INTO dbo.Users (Name, DateOfBirth, Designation, Email, PasswordHash) " +
            "OUTPUT INSERTED.UserId " +
            "VALUES (@Name, @DateOfBirth, @Designation, @Email, @PasswordHash)";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
        command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = user.DateOfBirth.Date;
        command.Parameters.Add("@Designation", SqlDbType.NVarChar, 10).Value = user.Designation;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = user.Email;
        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash;

        await connection.OpenAsync();
        return (int)(await command.ExecuteScalarAsync() ?? 0);
    }
}
