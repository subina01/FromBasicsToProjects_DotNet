using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Repositories;

public class MemberRepository
{
    public async Task InsertMemberAsync(SqlConnection conn, Member member)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Members (MemberId, Name, Email, Type)
                          VALUES (@Id, @Name, @Email, @Type)";

        cmd.Parameters.AddWithValue("@Id", member.MemberId);
        cmd.Parameters.AddWithValue("@Name", member.Name);
        cmd.Parameters.AddWithValue("@Email", member.Email);
        cmd.Parameters.AddWithValue("@Type", (int)member.Type);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<(Guid MemberId, MemberType Type)?> GetMemberByEmailAsync(SqlConnection conn, SqlTransaction transaction, string email)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"SELECT MemberId, Type FROM Members WHERE Email = @Email";
        cmd.Parameters.AddWithValue("@Email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ((Guid)reader["MemberId"], (MemberType)reader["Type"]);
        }

        return null;
    }

    public async Task<(Guid MemberId, string Name, string Email, MemberType Type)?> GetMemberDetailsByEmailAsync(SqlConnection conn, string email)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT MemberId, Name, Email, Type
                          FROM Members 
                          WHERE Email=@Email";

        cmd.Parameters.AddWithValue("@Email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return (
                (Guid)reader["MemberId"],
                reader["Name"].ToString()!,
                reader["Email"].ToString()!,
                (MemberType)reader["Type"]
            );
        }

        return null;
    }

    public async Task<List<(Guid MemberId, string Name, string Email, MemberType Type)>> GetAllMembersAsync(SqlConnection conn)
    {
        var members = new List<(Guid, string, string, MemberType)>();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT MemberId, Name, Email, Type 
                           FROM Members";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            members.Add((
                (Guid)reader["MemberId"],
                reader["Name"].ToString()!,
                reader["Email"].ToString()!,
                (MemberType)reader["Type"]
            ));
        }

        return members;
    }
}
