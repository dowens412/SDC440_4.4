using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MauiBasicAuth_David_Owens_4_4.Models;

namespace MauiBasicAuth_David_Owens_4_4.Services;

public class ApiService
{
    private const string BaseUrl =
#if ANDROID
        "http://10.0.2.2:5074";
#else
        "http://localhost:5074";
#endif

    private string? _basicToken;

    private HttpClient CreateClient()
    {
        var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };

        if (!string.IsNullOrWhiteSpace(_basicToken))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", _basicToken);

        return client;
    }

    public async Task<(bool ok, string message)> AuthenticateAsync(string username, string password)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        _basicToken = token;

        using var client = CreateClient();
        var resp = await client.GetAsync("/api/Values");

        if (resp.IsSuccessStatusCode)
            return (true, "Authenticated");

        if ((int)resp.StatusCode == 401)
            return (false, "Invalid username or password.");

        return (false, $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}");
    }

    public async Task<List<ItemModel>> GetItemsAsync()
    {
        using var client = CreateClient();
        var resp = await client.GetAsync("/api/Items");

        if (!resp.IsSuccessStatusCode)
            return new List<ItemModel>();

        var json = await resp.Content.ReadAsStringAsync();

        var items = JsonSerializer.Deserialize<List<ItemModel>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return items ?? new List<ItemModel>();
    }

    public async Task<(bool ok, string message)> AddItemAsync(ItemModel item)
    {
        using var client = CreateClient();

        var json = JsonSerializer.Serialize(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var resp = await client.PostAsync("/api/Items", content);

        if (resp.IsSuccessStatusCode)
            return (true, "Saved!");

        if ((int)resp.StatusCode == 401)
            return (false, "Unauthorized. Please login again.");

        var body = await resp.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(body))
            return (false, body);

        return (false, $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}");
    }
}