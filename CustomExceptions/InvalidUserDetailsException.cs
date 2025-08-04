namespace AuthServiceProject.CustomExceptions;

public class InvalidUserDetailsException : Exception
{
    public InvalidUserDetailsException()
    {
    }

    public InvalidUserDetailsException(string? message) : base(message)
    {
    }

    public InvalidUserDetailsException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}