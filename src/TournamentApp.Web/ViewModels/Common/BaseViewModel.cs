namespace TournamentApp.Web.ViewModels.Common;

public abstract class BaseViewModel
{
    public int? Id { get; set; }
    public bool IsEdit => Id.HasValue;
}
