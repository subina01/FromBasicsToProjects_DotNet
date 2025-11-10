using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Repositories;

public class BookCopyRepository
{
    public async Task InsertBookCopiesAsync(SqlConnection conn, SqlTransaction transaction, string isbn, int numCopies)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"INSERT INTO BookCopies (CopyId, ISBN, Status)
                          VALUES (@CopyId, @ISBN, @Status)";

        for (int i = 0; i < numCopies; i++)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@CopyId", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@ISBN", isbn);
            cmd.Parameters.AddWithValue("@Status", (int)BookStatus.Available);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> GetBorrowedCopiesCountAsync(SqlConnection conn, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT COUNT(*) 
            FROM BookCopies 
            WHERE ISBN = @ISBN AND Status = @Borrowed";

        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@Borrowed", (int)BookStatus.Borrowed);

        var result = await cmd.ExecuteScalarAsync();
        return result != DBNull.Value ? Convert.ToInt32(result) : 0;
    }

    public async Task<Guid?> GetAvailableCopyIdAsync(SqlConnection conn, SqlTransaction transaction, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"SELECT TOP 1 CopyId FROM BookCopies WHERE ISBN = @ISBN AND Status = @Status";
        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@Status", (int)BookStatus.Available);

        var result = await cmd.ExecuteScalarAsync();
        return result != null ? (Guid)result : null;
    }

    public async Task UpdateCopyStatusAsync(SqlConnection conn, SqlTransaction transaction, Guid copyId, BookStatus status)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"UPDATE BookCopies SET Status = @Status WHERE CopyId = @CopyId";
        cmd.Parameters.AddWithValue("@Status", (int)status);
        cmd.Parameters.AddWithValue("@CopyId", copyId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<(int Total, int Available, int Borrowed)> GetCopyStatisticsAsync(SqlConnection conn, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT 
                           COUNT(*) AS TotalCopies,
                           SUM(CASE WHEN Status = @Available THEN 1 ELSE 0 END) AS AvailableCopies,
                           SUM(CASE WHEN Status = @Borrowed THEN 1 ELSE 0 END) AS BorrowedCopies
                           FROM BookCopies
                           WHERE ISBN = @ISBN";

        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@Available", (int)BookStatus.Available);
        cmd.Parameters.AddWithValue("@Borrowed", (int)BookStatus.Borrowed);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            int total = Convert.ToInt32(reader["TotalCopies"]);
            int available = reader["AvailableCopies"] != DBNull.Value
                ? Convert.ToInt32(reader["AvailableCopies"])
                : 0;
            int borrowed = reader["BorrowedCopies"] != DBNull.Value
                ? Convert.ToInt32(reader["BorrowedCopies"])
                : 0;

            return (total, available, borrowed);
        }

        return (0, 0, 0);
    }

    public async Task<List<Guid>> GetAvailableCopyIdsAsync(SqlConnection conn, string isbn)
    {
        var copyIds = new List<Guid>();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT CopyId
            FROM BookCopies
            WHERE ISBN = @ISBN AND Status = @Available
            ORDER BY CopyId";

        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@Available", (int)BookStatus.Available);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            copyIds.Add((Guid)reader["CopyId"]);
        }

        return copyIds;
    }
}