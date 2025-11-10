using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryApp.dto;

namespace LibraryApp.Data;

public class BookRepository
{
    private readonly DatabaseHelper _dbHelper = new();

    public void InsertBook(Book book)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"INSERT INTO Books 
                             (ISBN, Title, PublishedYear, Edition, Genre, Language,
                              NumberOfPages, TotalCopies, AvailableCopies,
                              AuthorId, PublisherId, CreatedAt, UpdatedAt)
                             VALUES
                             (@ISBN, @Title, @PublishedYear, @Edition, @Genre, @Language,
                              @NumberOfPages, @TotalCopies, @AvailableCopies,
                              @AuthorId, @PublisherId, @CreatedAt, @UpdatedAt)";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@ISBN", book.ISBN);
        cmd.Parameters.AddWithValue("@Title", book.Title);
        cmd.Parameters.AddWithValue("@PublishedYear", book.PublishedYear);
        cmd.Parameters.AddWithValue("@Edition", book.Edition);
        cmd.Parameters.AddWithValue("@Genre", book.Genre);
        cmd.Parameters.AddWithValue("@Language", book.Language);
        cmd.Parameters.AddWithValue("@NumberOfPages", book.NumberOfPages);
        cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
        cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);
        cmd.Parameters.AddWithValue("@AuthorId", book.AuthorId);
        cmd.Parameters.AddWithValue("@PublisherId", book.PublisherId);
        cmd.Parameters.AddWithValue("@CreatedAt", book.CreatedAt);
        cmd.Parameters.AddWithValue("@UpdatedAt", book.UpdatedAt);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
    public List<dto.BookDisplay> GetAllBooksWithAuthorsAndPublishers()
    {
        var list = new List<dto.BookDisplay>();

        using var conn = _dbHelper.GetConnection();
        string query = @"
        SELECT 
            b.BookId,
            b.Title,
            b.ISBN,
            b.Edition,
            b.Genre,
            b.Language,
            b.PublishedYear,
            b.NumberOfPages,
            b.TotalCopies,
            b.AvailableCopies,
            a.FullName AS AuthorName,
            a.Nationality AS AuthorNationality,
            p.Name AS PublisherName,
            p.Address AS PublisherAddress,
            p.Email AS PublisherEmail,
            p.Website AS PublisherWebsite
        FROM Books b
        INNER JOIN Authors a ON b.AuthorId = a.AuthorId
        INNER JOIN Publishers p ON b.PublisherId = p.PublisherId
        ORDER BY b.Title;";

        using var cmd = new SqlCommand(query, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new dto.BookDisplay
            {
                BookId = Guid.Parse(reader["BookId"].ToString()!),
                Title = reader["Title"].ToString() ?? "",
                ISBN = reader["ISBN"].ToString() ?? "",
                Edition = reader["Edition"].ToString() ?? "",
                Genre = reader["Genre"].ToString() ?? "",
                Language = reader["Language"].ToString() ?? "",
                PublishedYear = Convert.ToInt32(reader["PublishedYear"]),
                NumberOfPages = Convert.ToInt32(reader["NumberOfPages"]),
                TotalCopies = Convert.ToInt32(reader["TotalCopies"]),
                AvailableCopies = Convert.ToInt32(reader["AvailableCopies"]),

                AuthorName = reader["AuthorName"].ToString() ?? "",
                AuthorNationality = reader["AuthorNationality"].ToString() ?? "",

                PublisherName = reader["PublisherName"].ToString() ?? "",
                PublisherAddress = reader["PublisherAddress"].ToString() ?? "",
                PublisherEmail = reader["PublisherEmail"].ToString() ?? "",
                PublisherWebsite = reader["PublisherWebsite"].ToString() ?? ""
            });
        }

        return list;
    }

    internal void DeleteBook(Guid bookId)
    {
        string query = "DELETE FROM Books WHERE BookId = @BookId";
        using SqlConnection conn = _dbHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@BookId", bookId);
        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();
    }

    public Book? GetBookById(Guid bookId)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"SELECT * FROM Books WHERE BookId = @BookId";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@BookId", bookId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Book
            {
                BookId = Guid.Parse(reader["BookId"].ToString()!),
                ISBN = reader["ISBN"].ToString() ?? "",
                Title = reader["Title"].ToString() ?? "",
                PublishedYear = Convert.ToInt32(reader["PublishedYear"]),
                Edition = reader["Edition"].ToString() ?? "",
                Genre = reader["Genre"].ToString() ?? "",
                Language = reader["Language"].ToString() ?? "",
                NumberOfPages = Convert.ToInt32(reader["NumberOfPages"]),
                TotalCopies = Convert.ToInt32(reader["TotalCopies"]),
                AvailableCopies = Convert.ToInt32(reader["AvailableCopies"]),
                AuthorId = Guid.Parse(reader["AuthorId"].ToString()!),
                PublisherId = Guid.Parse(reader["PublisherId"].ToString()!),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
        return null;
    }


    internal void UpdateBook(Book existingBook)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"
        UPDATE Books
        SET
            ISBN = @ISBN,
            Title = @Title,
            PublishedYear = @PublishedYear,
            Edition = @Edition,
            Genre = @Genre,
            Language = @Language,
            NumberOfPages = @NumberOfPages,
            TotalCopies = @TotalCopies,
            AvailableCopies = @AvailableCopies,
            AuthorId = @AuthorId,
            PublisherId = @PublisherId,
            UpdatedAt = @UpdatedAt
        WHERE BookId = @BookId";

        using SqlCommand cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@ISBN", existingBook.ISBN);
        cmd.Parameters.AddWithValue("@Title", existingBook.Title);
        cmd.Parameters.AddWithValue("@PublishedYear", existingBook.PublishedYear);
        cmd.Parameters.AddWithValue("@Edition", existingBook.Edition);
        cmd.Parameters.AddWithValue("@Genre", existingBook.Genre);
        cmd.Parameters.AddWithValue("@Language", existingBook.Language);
        cmd.Parameters.AddWithValue("@NumberOfPages", existingBook.NumberOfPages);
        cmd.Parameters.AddWithValue("@TotalCopies", existingBook.TotalCopies);
        cmd.Parameters.AddWithValue("@AvailableCopies", existingBook.AvailableCopies);
        cmd.Parameters.AddWithValue("@AuthorId", existingBook.AuthorId);
        cmd.Parameters.AddWithValue("@PublisherId", existingBook.PublisherId);
        cmd.Parameters.AddWithValue("@UpdatedAt", existingBook.UpdatedAt);
        cmd.Parameters.AddWithValue("@BookId", existingBook.BookId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}