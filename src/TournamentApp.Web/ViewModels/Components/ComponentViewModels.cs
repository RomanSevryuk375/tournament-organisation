namespace TournamentApp.Web.ViewModels.Components;

public sealed record PageTitleViewModel(
    string Title,
    string? Subtitle = null,
    string? BackUrl = null,
    string BackText = "Назад");

public sealed record EmptyCardViewModel(
    string Icon,
    string Title,
    string? Description = null,
    string? ActionText = null,
    string? ActionUrl = null,
    bool IsModalAction = false,
    string ActionVariant = "primary",
    bool Compact = false);

public sealed record BadgeViewModel(
    string Text,
    string Variant = "black-stroke",
    string? Icon = null);

public sealed record TeamPickerViewModel(
    List<TournamentApp.Domain.Models.Team> Teams,
    List<TournamentApp.Domain.Models.League> Leagues);

public sealed record MatchCardViewModel(
    TournamentApp.Domain.Models.Match Match,
    string? HomeTeamName = null,
    string? AwayTeamName = null);
