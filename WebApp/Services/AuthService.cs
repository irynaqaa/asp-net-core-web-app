namespace WebApp.Services

using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

public interface IAuthService
{
    Task<string> AuthenticateAsync(string username, string password);
}

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> AuthenticateAsync(string username, string password)
    {
        var requestBody = new { Username = username, Password = password };
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/authenticate", requestBody);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            // Handle exception (logging, rethrowing, etc.)
            throw new Exception("Authentication failed", ex);
        }
    }
}