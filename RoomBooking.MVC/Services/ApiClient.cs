using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using RoomBooking.MVC.Models;

namespace RoomBooking.MVC.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _httpClient.BaseAddress = new Uri(configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7237/");
    }

    public Task<ApiResult<T>> GetAsync<T>(string url)
    {
        return SendAsync<T>(HttpMethod.Get, url);
    }

    public Task<ApiResult<T>> PostAsync<T>(string url, object? body)
    {
        return SendAsync<T>(HttpMethod.Post, url, body);
    }

    public Task<ApiResult<T>> PutAsync<T>(string url, object? body = null)
    {
        return SendAsync<T>(HttpMethod.Put, url, body);
    }

    public Task<ApiResult<T>> DeleteAsync<T>(string url)
    {
        return SendAsync<T>(HttpMethod.Delete, url);
    }

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        using var request = new HttpRequestMessage(method, url);
        AddAuthorizationHeader(request);

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        try
        {
            using var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(content))
            {
                var apiResult = JsonSerializer.Deserialize<ApiResult<T>>(content, _jsonOptions);
                if (apiResult != null)
                {
                    return apiResult;
                }
            }

            return new ApiResult<T>
            {
                IsSuccess = response.IsSuccessStatusCode,
                Message = response.IsSuccessStatusCode ? null : BuildErrorMessage(response.StatusCode)
            };
        }
        catch (HttpRequestException)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                Message = "Cannot connect to RoomBooking.API. Please start the backend first."
            };
        }
        catch (TaskCanceledException)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                Message = "The API request timed out."
            };
        }
    }

    private void AddAuthorizationHeader(HttpRequestMessage request)
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static string BuildErrorMessage(System.Net.HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            System.Net.HttpStatusCode.BadRequest => "Bad request. Please check your input.",
            System.Net.HttpStatusCode.Unauthorized => "You need to login again.",
            System.Net.HttpStatusCode.Forbidden => "You do not have permission for this action.",
            System.Net.HttpStatusCode.NotFound => "The requested resource was not found.",
            _ => $"API request failed with status {(int)statusCode}."
        };
    }
}
