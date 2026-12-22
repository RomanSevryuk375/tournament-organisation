using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TournamentApp.Domain.Common;

namespace TournamentApp.Web.Extensions;

public static class ModelStateExtensions
{
    public static async Task<bool> ValidateAsync<T>(
        this ModelStateDictionary modelState,
        IValidator<T> validator,
        T model,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(model, cancellationToken);
        if (!validationResult.IsValid)
        {
            modelState.AddValidationErrors(validationResult);
        }

        return modelState.IsValid;
    }

    public static void AddValidationErrors(
        this ModelStateDictionary modelState,
        ValidationResult validationResult)
    {
        foreach (var error in validationResult.Errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
    }

    public static void AddDomainErrors(
        this ModelStateDictionary modelState,
        IEnumerable<DomainError> errors)
    {
        foreach (var error in errors)
        {
            modelState.AddModelError(error.Field, error.Message);
        }
    }

    public static string ToErrorMessage(this Result result) =>
        string.Join(" ", result.Errors.Select(e => e.Message));
}
