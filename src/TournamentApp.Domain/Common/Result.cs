namespace TournamentApp.Domain.Common;

public record DomainError(string Field, string Message);

public class Result
{
    public bool IsSuccess => Errors.Count == 0;
    public bool IsFailure => !IsSuccess;

    public IReadOnlyList<DomainError> Errors { get; }

    protected Result(IReadOnlyList<DomainError> errors) => Errors = errors;

    public static Result Success() => new([]);
    public static Result Failure(string field, string message) => new([new DomainError(field, message)]);
    public static Result Failure(IEnumerable<DomainError> errors) => new(errors.ToList());
}

public sealed class Result<T> : Result
{
    private readonly T? _value;
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access Value of a failed result.");

    private Result(T value) : base([]) => _value = value;
    private Result(IReadOnlyList<DomainError> errors) : base(errors) { }

    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failure(string field, string message) => new([new DomainError(field, message)]);
    public new static Result<T> Failure(IEnumerable<DomainError> errors) => new(errors.ToList());
}
