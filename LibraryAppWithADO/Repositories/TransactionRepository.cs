using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Repositories;

public class TransactionRepository
{
    public async Task<int> GetBorrowedBooksCountAsync(SqlConnection conn, SqlTransaction? transaction, Guid memberId)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            SELECT COUNT(*)
            FROM Transactions t
            WHERE t.MemberId = @MemberId 
            AND t.TransactionType = @BorrowType
            AND NOT EXISTS (
                SELECT 1 FROM Transactions t2 
                WHERE t2.CopyId = t.CopyId 
                AND t2.TransactionType = @ReturnType
                AND t2.TransactionDate > t.TransactionDate
            )";

        cmd.Parameters.AddWithValue("@MemberId", memberId);
        cmd.Parameters.AddWithValue("@BorrowType", (int)TransactionType.Borrow);
        cmd.Parameters.AddWithValue("@ReturnType", (int)TransactionType.Return);

        var result = await cmd.ExecuteScalarAsync();
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task InsertBorrowTransactionAsync(SqlConnection conn, SqlTransaction transaction, Guid memberId, string isbn, Guid copyId, DateTime dueDate)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"INSERT INTO Transactions (MemberId, BookISBN, CopyId, TransactionType, TransactionDate, DueDate)
                            VALUES (@MemberId, @ISBN, @CopyId, @Type, @Date, @Due)";

        cmd.Parameters.AddWithValue("@MemberId", memberId);
        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@CopyId", copyId);
        cmd.Parameters.AddWithValue("@Type", (int)TransactionType.Borrow);
        cmd.Parameters.AddWithValue("@Date", DateTime.Now);
        cmd.Parameters.AddWithValue("@Due", dueDate);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task InsertReturnTransactionAsync(SqlConnection conn, SqlTransaction transaction, Guid memberId, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"INSERT INTO Transactions (MemberId, BookISBN, TransactionType, TransactionDate)
                          VALUES (@MemberId, @ISBN, @Type, @Date)";

        cmd.Parameters.AddWithValue("@MemberId", memberId);
        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@Type", (int)TransactionType.Return);
        cmd.Parameters.AddWithValue("@Date", DateTime.Now);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<Guid?> GetBorrowedCopyIdAsync(SqlConnection conn, SqlTransaction transaction, Guid memberId, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"SELECT TOP 1 t.CopyId
                           FROM Transactions t
                           INNER JOIN BookCopies bc ON t.CopyId = bc.CopyId
                           WHERE t.MemberId = @MemberId 
                           AND t.BookISBN = @ISBN
                           AND t.TransactionType = @BorrowType
                           AND NOT EXISTS (
                           SELECT 1 FROM Transactions t2
                           WHERE t2.CopyId = t.CopyId
                           AND t2.TransactionType = @ReturnType
                           AND t2.TransactionDate > t.TransactionDate)
                           ORDER BY t.TransactionDate DESC";

        cmd.Parameters.AddWithValue("@MemberId", memberId);
        cmd.Parameters.AddWithValue("@ISBN", isbn);
        cmd.Parameters.AddWithValue("@BorrowType", (int)TransactionType.Borrow);
        cmd.Parameters.AddWithValue("@ReturnType", (int)TransactionType.Return);

        var result = await cmd.ExecuteScalarAsync();
        return result != null ? (Guid)result : null;
    }

    public async Task<List<(Guid CopyId, string ISBN, string Title, DateTime DueDate)>> GetBorrowedBooksForMemberAsync(SqlConnection conn, Guid memberId)
    {
        var borrowedBooks = new List<(Guid, string, string, DateTime)>();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT DISTINCT bc.CopyId, b.ISBN, b.Title, t.DueDate
            FROM Transactions t
            INNER JOIN Books b ON t.BookISBN = b.ISBN
            INNER JOIN BookCopies bc ON bc.ISBN = b.ISBN
            WHERE t.MemberId = @MemberId 
            AND t.TransactionType = @BorrowType
            AND bc.Status = @BorrowedStatus
            AND NOT EXISTS (
                SELECT 1 FROM Transactions t2 
                WHERE t2.BookISBN = t.BookISBN 
                AND t2.MemberId = t.MemberId
                AND t2.TransactionType = @ReturnType
                AND t2.TransactionDate > t.TransactionDate
            )
            ORDER BY t.DueDate";

        cmd.Parameters.AddWithValue("@MemberId", memberId);
        cmd.Parameters.AddWithValue("@BorrowType", (int)TransactionType.Borrow);
        cmd.Parameters.AddWithValue("@ReturnType", (int)TransactionType.Return);
        cmd.Parameters.AddWithValue("@BorrowedStatus", (int)BookStatus.Borrowed);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            borrowedBooks.Add((
                (Guid)reader["CopyId"],
                reader["ISBN"].ToString()!,
                reader["Title"].ToString()!,
                (DateTime)reader["DueDate"]
            ));
        }

        return borrowedBooks;
    }
}