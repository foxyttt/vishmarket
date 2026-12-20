namespace PaymentsService.Models.Exceptions;

public sealed class ValidationException : Exception
{
    public ValidationException(string message) : base(message) {}
}
