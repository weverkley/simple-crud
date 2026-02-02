namespace CRUD.Application.Common
{
    public enum ServiceErrorType
    {
        Validation,
        NotFound
    }

    public class ServiceResult
    {
        public bool Success { get; private set; }
        public ServiceErrorType? ErrorType { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;

        public static ServiceResult Ok()
        {
            return new ServiceResult { Success = true };
        }

        public static ServiceResult Fail(ServiceErrorType type, string message)
        {
            return new ServiceResult
            {
                Success = false,
                ErrorType = type,
                ErrorMessage = message
            };
        }
    }

    public class ServiceResult<T>
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public ServiceErrorType? ErrorType { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;

        public static ServiceResult<T> Ok(T data)
        {
            return new ServiceResult<T> { Success = true, Data = data };
        }

        public static ServiceResult<T> Fail(ServiceErrorType type, string message)
        {
            return new ServiceResult<T>
            {
                Success = false,
                ErrorType = type,
                ErrorMessage = message
            };
        }
    }
}
