using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Repositories;

public class BookRepository
{
    private readonly string _connectionString;

    public BookRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InsertBookAsync(SqlConnection conn, SqlTransaction transaction, Book book)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"INSERT INTO Books (ISBN, Title, Author, PublicationYear)
                          VALUES (@ISBN, @Title, @Author, @Year)";

        cmd.Parameters.AddWithValue("@ISBN", book.ISBN);
        cmd.Parameters.AddWithValue("@Title", book.Title);
        cmd.Parameters.AddWithValue("@Author", book.Author);
        cmd.Parameters.AddWithValue("@Year", book.PublicationYear);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<Book?> GetBookByIsbnAsync(SqlConnection conn, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT ISBN, Title, Author, PublicationYear
                        FROM Books
                        WHERE ISBN = @ISBN";

        cmd.Parameters.AddWithValue("@ISBN", isbn);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Book(
                reader["ISBN"].ToString()!,
                reader["Title"].ToString()!,
                reader["Author"].ToString()!,
                Convert.ToInt32(reader["PublicationYear"])
            );
        }

        return null;
    }

    public async Task<string> GetBookTitleAsync(SqlConnection conn, SqlTransaction transaction, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"SELECT Title FROM Books WHERE ISBN = @ISBN";
        cmd.Parameters.AddWithValue("@ISBN", isbn);

        var titleObj = await cmd.ExecuteScalarAsync();
        return titleObj != null && titleObj != DBNull.Value
            ? titleObj.ToString()!
            : "Unknown Title";
    }

    public async Task DeleteBookAsync(SqlConnection conn, string isbn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"DELETE FROM Books WHERE ISBN = @ISBN";
        cmd.Parameters.AddWithValue("@ISBN", isbn);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<(string ISBN, string Title, string Author, int Year, int TotalCopies, int AvailableCopies)>> GetAllBooksAsync(SqlConnection conn)
    {
        var books = new List<(string, string, string, int, int, int)>();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT 
                b.ISBN, 
                b.Title, 
                b.Author, 
                b.PublicationYear,
                COUNT(c.CopyId) as TotalCopies,
                SUM(CASE WHEN c.Status = @Available THEN 1 ELSE 0 END) as AvailableCopies
            FROM Books b
            LEFT JOIN BookCopies c ON b.ISBN = c.ISBN
            GROUP BY b.ISBN, b.Title, b.Author, b.PublicationYear
            ORDER BY b.Title";

        cmd.Parameters.AddWithValue("@Available", (int)BookStatus.Available);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            int totalCopies = Convert.ToInt32(reader["TotalCopies"]);
            int availableCopies = reader["AvailableCopies"] != DBNull.Value
                ? Convert.ToInt32(reader["AvailableCopies"])
                : 0;

            books.Add((
                reader["ISBN"].ToString()!,
                reader["Title"].ToString()!,
                reader["Author"].ToString()!,
                Convert.ToInt32(reader["PublicationYear"]),
                totalCopies,
                availableCopies
            ));
        }

        return books;
    }
}