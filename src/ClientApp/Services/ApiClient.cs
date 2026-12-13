using System.Net.Http.Headers;
using System.Text.Json;

namespace ClientApp.Services;

public record ApiResult<T>(bool Ok, T? Data, string? Error, int Status);

/// <summary>Calls the API Gateway and forwards the logged-in user's JWT.</summary>
public class ApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _ctx;

    public ApiClient(HttpClient http, IHttpContextAccessor ctx, IConfiguration config)
    {
        _http = http;
        _ctx = ctx;
        _http.BaseAddress = new Uri(config["Gateway:BaseUrl"] ?? "http://localhost:5000");
    }

    public Task<ApiResult<T>> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url, null);
    public Task<ApiResult<T>> PostAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Post, url, body);
    public Task<ApiResult<T>> PutAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Put, url, body);
    public Task<ApiResult<object>> DeleteAsync(string url) => SendAsync<object>(HttpMethod.Delete, url, null);

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body)
    {
        using var req = new HttpRequestMessage(method, url);

        var token = _ctx.HttpContext?.Session.GetString("token");
        if (!string.IsNullOrEmpty(token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (body is not null)
            req.Content = JsonContent.Create(body, options: Json);

        try
        {
            using var res = await _http.SendAsync(req);
            var text = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
                return new ApiResult<T>(true, ReadData<T>(text), null, (int)res.StatusCode);

            return new ApiResult<T>(false, default, ErrorText(res.StatusCode, text), (int)res.StatusCode);
        }
        catch (HttpRequestException)
        {
            return new ApiResult<T>(false, default, "Cannot reach the API Gateway. Check that it is running on port 5000.", 0);
        }
        catch (TaskCanceledException)
        {
            return new ApiResult<T>(false, default, "The service took too long to respond.", 0);
        }
    }

    // Some services answer a success with plain text (e.g. "Supply request updated successfully.")
    // instead of JSON. That is still a success, so never crash on it.
    private static T? ReadData<T>(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return default;
        try
        {
            return JsonSerializer.Deserialize<T>(text, Json);
        }
        catch (JsonException)
        {
            if (typeof(T) == typeof(string))
                return (T)(object)text;
            return default;
        }
    }

    private static string ErrorText(System.Net.HttpStatusCode code, string text)
    {
        try
        {
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(root.GetString()))
                return root.GetString()!;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                    return m.GetString()!;
                // ASP.NET validation problem: show the first field error
                if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                    foreach (var field in errs.EnumerateObject())
                        if (field.Value.ValueKind == JsonValueKind.Array && field.Value.GetArrayLength() > 0)
                            return field.Value[0].GetString() ?? "Please check the details you entered.";
            }
        }
        catch (JsonException)
        {
            // Plain-text message from a service, e.g. BadRequest("Farmer not found.")
            var plain = text?.Trim();
            if ((int)code is >= 400 and < 500 && (int)code is not 401 and not 403 && (int)code != 404
                && !string.IsNullOrEmpty(plain) && plain.Length <= 300 && !plain.StartsWith("<"))
                return plain;
        }

        return (int)code switch
        {
            401 => "Your session has expired. Please log in again.",
            403 => "You do not have permission to do this.",
            404 => "Not found.",
            502 or 503 => "That service is not available right now.",
            _ => $"Request failed ({(int)code})."
        };
    }
}
