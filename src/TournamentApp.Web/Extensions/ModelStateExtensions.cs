using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TournamentApp.Domain.Common;

namespace TournamentApp.Web.Extensions;

public static class ModelStateExtensions
{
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
}
