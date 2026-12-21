using FluentValidation;
using TournamentApp.Application;
using TournamentApp.Web.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddTournamentServices();
builder.Services.AddTournamentDbContext(builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<CountryFormViewModelValidator>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
