using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Services;

public class ParticipantService(
    TournamentDbContext context,
    IConfiguration configuration) : IParticipantService
{
    private readonly TournamentDbContext _context = context;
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
        command.Parameters.AddWithValue("@Name", participant.Name.Trim());
        command.Parameters.AddWithValue("@Email", NormalizeOptional(participant.Email));
        command.Parameters.AddWithValue("@Phone", NormalizeOptional(participant.Phone));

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
        command.Parameters.AddWithValue("@Name", participant.Name.Trim());
        command.Parameters.AddWithValue("@Email", NormalizeOptional(participant.Email));
        command.Parameters.AddWithValue("@Phone", NormalizeOptional(participant.Phone));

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

    public Task<bool> IsEmailTakenAsync(string email, int? excludeParticipantId = null)
    {
        var normalized = email.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalized))
        {
            return Task.FromResult(false);
        }

        return _context.Participants
            .AsNoTracking()
            .AnyAsync(p =>
                p.Email != null &&
                p.Email.Trim().ToLower() == normalized &&
                (!excludeParticipantId.HasValue || p.Id != excludeParticipantId.Value));
    }

    public Task<bool> IsPhoneTakenAsync(string phone, int? excludeParticipantId = null)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(digits))
        {
            return Task.FromResult(false);
        }

        return _context.Participants
            .AsNoTracking()
            .AnyAsync(p =>
                p.Phone != null &&
                p.Phone.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("+", "") == digits &&
                (!excludeParticipantId.HasValue || p.Id != excludeParticipantId.Value));
    }

    private static object NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
    }
}
