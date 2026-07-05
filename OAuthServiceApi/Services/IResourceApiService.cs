namespace OAuthServiceApi.Services
{
    public interface IResourceApiService
    {
        Task<dynamic> GetSecureData(string accessToken);
    }
}