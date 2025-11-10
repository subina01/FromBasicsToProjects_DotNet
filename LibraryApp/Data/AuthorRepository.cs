using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Data;

public class AuthorRepository
{
    private readonly DatabaseHelper _dbHelper = new();

    public Guid InsertAuthor(Author author)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"INSERT INTO Authors (FullName, Biography, DateOfBirth, Nationality)
                             OUTPUT INSERTED.AuthorId
                             VALUES (@FullName, @Biography, @DateOfBirth, @Nationality)";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@FullName", author.FullName);
        cmd.Parameters.AddWithValue("@Biography", author.Biography);
        cmd.Parameters.AddWithValue("@DateOfBirth", author.DateOfBirth);
        cmd.Parameters.AddWithValue("@Nationality", author.Nationality);

        conn.Open();
        return (Guid)cmd.ExecuteScalar(); 
    }

    internal Author? GetAuthorById(Guid authorId)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"SELECT AuthorId, FullName, Biography, DateOfBirth, Nationality
                         FROM Authors WHERE AuthorId = @AuthorId";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@AuthorId", authorId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Author
            {
                AuthorId = Guid.Parse(reader["AuthorId"].ToString()!),
                FullName = reader["FullName"].ToString() ?? "",
                Biography = reader["Biography"].ToString() ?? "",
                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                Nationality = reader["Nationality"].ToString() ?? ""
            };
        }
        return null;
    }
    internal void UpdateAuthor(Author author)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"UPDATE Authors 
                         SET FullName = @FullName,
                             Biography = @Biography,
                             DateOfBirth = @DateOfBirth,
                             Nationality = @Nationality
                         WHERE AuthorId = @AuthorId";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@FullName", author.FullName);
        cmd.Parameters.AddWithValue("@Biography", author.Biography);
        cmd.Parameters.AddWithValue("@DateOfBirth", author.DateOfBirth);
        cmd.Parameters.AddWithValue("@Nationality", author.Nationality);
        cmd.Parameters.AddWithValue("@AuthorId", author.AuthorId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
