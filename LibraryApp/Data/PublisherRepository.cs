using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Data;

public class PublisherRepository
{
    private readonly DatabaseHelper _dbHelper = new();

    public Guid InsertPublisher(Publisher publisher)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"INSERT INTO Publishers (Name, Address, Website, Email)
                             OUTPUT INSERTED.PublisherId
                             VALUES (@Name, @Address, @Website, @Email)";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Name", publisher.Name);
        cmd.Parameters.AddWithValue("@Address", publisher.Address);
        cmd.Parameters.AddWithValue("@Website", publisher.Website);
        cmd.Parameters.AddWithValue("@Email", publisher.Email);

        conn.Open();
        return (Guid)cmd.ExecuteScalar(); 
    }

    internal Publisher? GetPublisherById(Guid publisherId)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"SELECT PublisherId, Name, Address, Website, Email
                         FROM Publishers
                         WHERE PublisherId = @PublisherId";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@PublisherId", publisherId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Publisher
            {
                PublisherId = Guid.Parse(reader["PublisherId"].ToString()!),
                Name = reader["Name"].ToString()!,
                Address = reader["Address"].ToString()!,
                Website = reader["Website"].ToString()!,
                Email = reader["Email"].ToString()!
            };
        }

        return null;
    }

    internal void UpdatePublisher(Publisher publisher)
    {
        using SqlConnection conn = _dbHelper.GetConnection();
        string query = @"UPDATE Publishers
                         SET Name = @Name,
                             Address = @Address,
                             Website = @Website,
                             Email = @Email
                         WHERE PublisherId = @PublisherId";

        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Name", publisher.Name);
        cmd.Parameters.AddWithValue("@Address", publisher.Address);
        cmd.Parameters.AddWithValue("@Website", publisher.Website);
        cmd.Parameters.AddWithValue("@Email", publisher.Email);
        cmd.Parameters.AddWithValue("@PublisherId", publisher.PublisherId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
