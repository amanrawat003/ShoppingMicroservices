namespace Shared.Common.Exceptions;

public class ValidationException : AppException
{
    public ValidationException(string message)
        : base(message)
    {
    }
}