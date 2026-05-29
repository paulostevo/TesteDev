namespace API.Business.Exceptions;

public class ValidationException : BusinessException
{
    public ValidationException(Dictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public Dictionary<string, string[]> Errors { get; }
}
