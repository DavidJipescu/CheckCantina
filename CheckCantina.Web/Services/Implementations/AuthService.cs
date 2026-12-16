using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CheckCantina.Web.Services.Implementations;

/// <summary>
/// Serviciu responsabil de autentificarea și înregistrarea utilizatorilor cu email instituțional UPB.
/// </summary>
public class AuthService : IAuthService
{
    private static readonly string[] AllowedDomains = { "@stud.upb.ro", "@upb.ro" };
    private readonly IUserRepository _userRepository;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool IsValidPolitehnicaEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        string normalized = email.Trim().ToLowerInvariant();
        return AllowedDomains.Any(domain => normalized.EndsWith(domain, StringComparison.OrdinalIgnoreCase) && normalized.Length > domain.Length);
    }

    public async Task<ServiceResult<AuthenticatedUserDto>> AuthenticateAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (!IsValidPolitehnicaEmail(dto.Email))
        {
            return ServiceResult<AuthenticatedUserDto>.Fail(
                "Autentificarea este permisă doar cu adresa de email instituțională Politehnica (@stud.upb.ro sau @upb.ro).");
        }

        var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (user is null)
        {
            return ServiceResult<AuthenticatedUserDto>.Fail("Email sau parolă incorectă.");
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return ServiceResult<AuthenticatedUserDto>.Fail("Email sau parolă incorectă.");
        }

        return ServiceResult<AuthenticatedUserDto>.Ok(new AuthenticatedUserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }

    public async Task<ServiceResult<AuthenticatedUserDto>> RegisterStudentAsync(
        RegisterDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (!IsValidPolitehnicaEmail(dto.Email))
        {
            return ServiceResult<AuthenticatedUserDto>.Fail(
                "Înregistrarea este permisă doar cu emailul de Politehnica (@stud.upb.ro sau @upb.ro).");
        }

        string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _userRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            return ServiceResult<AuthenticatedUserDto>.Fail("Există deja un cont înregistrat cu acest email.");
        }

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            Role = UserRole.Student,
            CreatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        var created = await _userRepository.AddAsync(user, cancellationToken);
        return ServiceResult<AuthenticatedUserDto>.Ok(new AuthenticatedUserDto
        {
            Id = created.Id,
            FullName = created.FullName,
            Email = created.Email,
            Role = created.Role.ToString()
        });
    }
}
