namespace AuthorizationServer.Dtos
{
    public sealed record LoginRequestDto(string Email, string Password, string? ReturnUrl);
}