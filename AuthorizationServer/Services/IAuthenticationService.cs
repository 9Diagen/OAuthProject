using AuthorizationServer.Dtos;

namespace AuthorizationServer.Services;

public interface IAuthenticationService
{
    Task<bool> LoginAsync(LoginRequestDto request);
}