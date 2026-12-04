namespace StudentPortal.Api.Models;

public static class Roles
{
    public const string Teacher = "Teacher";
    public const string Student = "Student";

    /// <summary>Returns "Teacher" or "Student" (any casing accepted), otherwise null.</summary>
    public static string? Normalize(string? value)
    {
        if (string.Equals(value?.Trim(), Teacher, StringComparison.OrdinalIgnoreCase)) return Teacher;
        if (string.Equals(value?.Trim(), Student, StringComparison.OrdinalIgnoreCase)) return Student;
        return null;
    }
}
