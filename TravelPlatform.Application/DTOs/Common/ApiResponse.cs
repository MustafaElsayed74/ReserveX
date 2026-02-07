namespace TravelPlatform.Application.DTOs.Common;

public record ApiResponse<T>(
    bool Success,
    T? Data = default,
    ApiError? Error = null
);

public record ApiResponse(
    bool Success,
    object? Data = null,
    ApiError? Error = null
);

public record ApiError(
    string Code,
    string Message,
    Dictionary<string, string[]>? Details = null
);

public record PagedResponse<T>(
    IEnumerable<T> Items,
    int Total,
    int PerPage,
    int CurrentPage
);

public static class ApiResponses
{
    public static ApiResponse<T> Ok<T>(T data) => new(true, data);
    public static ApiResponse Ok() => new(true);

    public static ApiResponse<T> Fail<T>(string code, string message) =>
        new(false, default, new ApiError(code, message));

    public static ApiResponse Fail(string code, string message) =>
        new(false, null, new ApiError(code, message));

    public static ApiResponse ValidationFail(Dictionary<string, string[]> details) =>
        new(false, null, new ApiError("VALIDATION_ERROR", "One or more validation errors occurred.", details));
}
