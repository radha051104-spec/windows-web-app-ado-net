using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace StudentPortal.Tests;

/// <summary>SqlException has no public constructor, so tests create an instance without calling one.</summary>
public static class SqlExceptionFactory
{
    public static SqlException Create() =>
        (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));
}
