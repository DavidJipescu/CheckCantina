using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

public record ServiceResult(bool Success, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);

    public static ServiceResult Fail(string errorMessage) => new(false, errorMessage);
}

public record ServiceResult<T>(bool Success, T? Data, string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T data) => new(true, data);

    public static ServiceResult<T> Fail(string errorMessage) => new(false, default, errorMessage);
}

public interface ICantinaWriteService
{
    Task<ServiceResult<int>> CreateCantinaAsync(CreateCantinaDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateCantinaAsync(UpdateCantinaDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteCantinaAsync(int id, CancellationToken cancellationToken = default);
}
