using Microsoft.Data.SqlClient;
using System.Data;
using TournamentApp.Interfaces;
using TournamentApp.Models;

namespace TournamentApp.Services;

public class ParticipantService(IConfiguration configuration) : IParticipantService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ??
                           throw new ArgumentException("Connection string not found");

    public async Task<List<Participant>> GetAllParticipantsAsync()
    {
        var participants = new List<Participant>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetAllParticipants", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var participant = new Participant
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                CreatedAt = reader.GetDateTime("CreatedAt")
            };

            participants.Add(participant);
        }

        return participants;
    }

    public async Task<Participant> CreateParticipantAsync(Participant participant)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_CreateParticipant", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@Name", participant.Name);
        command.Parameters.AddWithValue("@Email", (object?)participant.Email ?? DBNull.Value);
        command.Parameters.AddWithValue("@Phone", (object?)participant.Phone ?? DBNull.Value);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        participant.Id = reader.GetInt32("ParticipantId");
        participant.CreatedAt = DateTime.Now;

        return participant;
    }

    public async Task<Participant?> GetParticipantByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_GetParticipantById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ParticipantId", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Participant
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                CreatedAt = reader.GetDateTime("CreatedAt")
            };
        }

        return null;
    }

    public async Task<bool> UpdateParticipantAsync(int id, Participant participant)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_UpdateParticipant", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ParticipantId", id);
        command.Parameters.AddWithValue("@Name", participant.Name);
        command.Parameters.AddWithValue("@Email", (object?)participant.Email ?? DBNull.Value);
        command.Parameters.AddWithValue("@Phone", (object?)participant.Phone ?? DBNull.Value);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        return reader.GetInt32("RowsAffected") > 0;
    }

    public async Task<bool> DeleteParticipantAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = new SqlCommand("sp_DeleteParticipant", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ParticipantId", id);

        using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        var rowsAffected = reader.GetInt32("RowsAffected");
        var errorMessage = reader.GetString("ErrorMessage");

        if (!string.IsNullOrEmpty(errorMessage))
            return false;

        return rowsAffected > 0;
    }
}
