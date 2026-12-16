using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthenticatedUserDto>> AuthenticateAsync(LoginDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult<AuthenticatedUserDto>> RegisterStudentAsync(RegisterDto dto, CancellationToken cancellationToken = default);

    bool IsValidPolitehnicaEmail(string email);
}
