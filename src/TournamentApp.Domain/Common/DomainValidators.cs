namespace TournamentApp.Domain.Common;

public static class DomainValidators
{
    public static void ValidateName(
        string? name,
        List<DomainError> errors,
        int maxLength,
        string fieldName = "Name",
        string displayName = "Название",
        bool isRequired = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            if (isRequired)
            {
                errors.Add(new(fieldName,
                    $"{displayName} обязательно."));
            }

            return;
        }

        if (name.Trim().Length > maxLength)
        {
            errors.Add(new(fieldName,
                $"{displayName} не может быть длиннее {maxLength} символов."));
        }
    }

    public static void ValidateRange<T>(
        T value,
        T min,
        T max,
        List<DomainError> errors,
        string fieldName,
        string displayName) where T : IComparable<T>
    {
        if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
        {
            errors.Add(new(fieldName,
                $"{displayName} должно быть от {min} до {max}."));
        }
    }

    public static void ValidateEnum<TEnum>(
        TEnum value,
        List<DomainError> errors,
        string fieldName,
        string errorMessage) where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            errors.Add(new(fieldName, errorMessage));
        }
    }

    public static void ValidateId(
        int id,
        List<DomainError> errors,
        string fieldName,
        string errorMessage)
    {
        if (id <= 0)
        {
            errors.Add(new(fieldName, errorMessage));
        }
    }
}
