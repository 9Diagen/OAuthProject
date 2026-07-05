using System.Net.Http.Headers;

namespace OAuthServiceApi.Services;

public class ResourceApiService : IResourceApiService
{

    public async Task<dynamic> GetSecureData(string accessToken)
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        
        var result = await httpClient.GetAsync("http://localhost:5279/api/get-secure-data");
        return await result.Content.ReadAsStringAsync();
    }

}