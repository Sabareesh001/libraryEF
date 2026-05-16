using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using library.Contexts;
using Microsoft.EntityFrameworkCore;

namespace library.Services;

/// <summary>
/// Service for calling PostgreSQL stored functions
/// </summary>
public class StoredFunctionService
{
    private readonly LibraryContext _context;

    public StoredFunctionService(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets total unpaid fines for a member using PostgreSQL function
    /// </summary>
    public async Task<decimal> GetMemberTotalFinesAsync(int memberId)
    {
        // Call PostgreSQL function via raw SQL
        var result = await _context.Database.SqlQueryRaw<decimal>(
            "SELECT get_member_total_fines({0})",
            memberId
        ).FirstOrDefaultAsync();

        return result;
    }

    /// <summary>
    /// Executes a raw SQL query safely
    /// </summary>
    public async Task<List<T>> ExecuteRawQueryAsync<T>(string sql, params object[] parameters) where T : class
    {
        var results = new List<T>();
        var connection = _context.Database.GetDbConnection();

        try
        {
            if (connection.State == System.Data.ConnectionState.Closed)
                await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = sql;
            
            // Note: Parameter handling should be done safely in production
            foreach (var param in parameters)
            {
                var dbParam = command.CreateParameter();
                dbParam.Value = param;
                command.Parameters.Add(dbParam);
            }

            using var reader = await command.ExecuteReaderAsync();
            // Implement proper mapping based on T and reader results
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        return results;
    }
}
