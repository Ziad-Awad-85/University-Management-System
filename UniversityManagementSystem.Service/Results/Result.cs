namespace UniversityManagementSystem.Service.Results
{
    public class Result<TResult>
    {
        public bool IsSuccess { get; init; }
        public TResult? Data { get; init; }
        public string? Error { get; init; }
        public ErrorType? ErrorType { get; init; }


        public static Result<TResult> Success(TResult data)
            => new()
            {
                IsSuccess = true,
                Data = data
            };

        public static Result<TResult> Failure(string error, ErrorType? errorType = null)
            => new()
            {
                IsSuccess = false,
                Error = error,
                ErrorType = errorType
            };
    }
}
