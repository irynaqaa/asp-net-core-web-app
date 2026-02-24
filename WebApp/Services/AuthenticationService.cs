namespace WebApp.Services

open System
open System.Net.Http
open System.Text
open System.Threading.Tasks
open Microsoft.Extensions.Logging
open Newtonsoft.Json

public interface IAuthenticationService
{
    Task NotifyServerOfLogout(string userId);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(HttpClient httpClient, ILogger<AuthenticationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task NotifyServerOfLogout(string userId)
    {
        var authenticate = new Authenticate { UserId = userId };
        var json = JsonConvert.SerializeObject(authenticate);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("https://yourserver.com/api/logout", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying server of logout for user {UserId}", userId);
        }
    }
}

public class Authenticate
{
    public string UserId { get; set; }
}