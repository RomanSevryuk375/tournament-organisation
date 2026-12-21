using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TournamentApp.Application.Interfaces;
using TournamentApp.Application.Persistence;
using TournamentApp.Application.Services;

namespace TournamentApp.Application;

public static class DependecyInjection
{
    public static IServiceCollection AddTournamentDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TournamentDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(TournamentDbContext).Assembly.FullName)));

        return services;
    }

    public static IServiceCollection AddTournamentServices(this IServiceCollection services)
    {
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ILeagueService, LeagueService>();
        services.AddScoped<IMatchService, MatchService>();
        services.AddScoped<IParticipantService, ParticipantService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<ITournamentService, TournamentService>();

        return services;
    }
}
