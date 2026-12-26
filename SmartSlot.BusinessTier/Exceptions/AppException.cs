namespace SmartSlot.BusinessTier.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode { get; }

        public AppException(string message, int statusCode = 400)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public sealed class UnauthorizedAppException : AppException
    {
        public UnauthorizedAppException(string message = "Unauthorized.")
            : base(message, 401)
        {
        }
    }

    public sealed class ForbiddenAppException : AppException
    {
        public ForbiddenAppException(string message = "Forbidden.")
            : base(message, 403)
        {
        }
    }

    public sealed class NotFoundAppException : AppException
    {
        public NotFoundAppException(string message = "Resource not found.")
            : base(message, 404)
        {
        }
    }

    public sealed class ConflictAppException : AppException
    {
        public ConflictAppException(string message = "Conflict.")
            : base(message, 409)
        {
        }
    }
}
