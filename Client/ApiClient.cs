using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

public class ApiClient
{
    private readonly HttpClient _http;
    public string Token { get; private set; } = "";

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
    }

    public async Task<bool> Register(string username, string password)
    {
        var res = await _http.PostAsJsonAsync(
            "api/auth/register",
            new { username, password });

        return await HandleAuth(res);
    }

    public async Task<bool> Login(string username, string password)
    {
        var res = await _http.PostAsJsonAsync(
            "api/auth/login",
            new { username, password });

        return await HandleAuth(res);
    }

    private async Task<bool> HandleAuth(HttpResponseMessage res)
    {
        var json = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
        {
            Console.WriteLine(json);
            return false;
        }

        var data = JsonSerializer.Deserialize<AuthResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (data == null || string.IsNullOrWhiteSpace(data.token))
            return false;

        Token = data.token.Trim();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", Token);

        return true;
    }

    public async Task<string> CreateArray(int[] values)
    {
        var res = await _http.PostAsJsonAsync(
            "api/arrays/create",
            values);

        return await Read(res);
    }

    public async Task<string> GetArrays()
    {
        var res = await _http.GetAsync("api/arrays/all");
        return await Read(res);
    }

    public async Task<string> GetArrayById(int id)
    {
        var res = await _http.GetAsync($"api/arrays/{id}");
        return await Read(res);
    }

    public async Task<string> Sort(int id)
    {
        var res = await _http.PostAsync(
            $"api/arrays/{id}/sort",
            null);

        return await Read(res);
    }

    public async Task<string> Slice(int id, int start, int end)
    {
        var res = await _http.GetAsync(
            $"api/arrays/{id}/slice?start={start}&end={end}");

        return await Read(res);
    }

    public async Task<string> PushFront(int id, int value)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/arrays/{id}/push-front",
            value);

        return await Read(res);
    }

    public async Task<string> PushBack(int id, int value)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/arrays/{id}/push-back",
            value);

        return await Read(res);
    }

    public async Task<string> Insert(int id, int index, int value)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/arrays/{id}/insert",
            new { index, value });

        return await Read(res);
    }

    public async Task<string> Delete(int id)
    {
        var res = await _http.DeleteAsync(
            $"api/arrays/{id}");

        return await Read(res);
    }

    public async Task<string> GetHistory()
    {
        var res = await _http.GetAsync(
            "api/arrays/history");

        return await Read(res);
    }

    public async Task<string> ClearHistory()
    {
        var res = await _http.DeleteAsync(
            "api/arrays/history");

        return await Read(res);
    }

    public async Task<string> ChangePassword(
        string oldPassword,
        string newPassword)
    {
        var res = await _http.PatchAsJsonAsync(
            "api/auth/change-password",
            new
            {
                oldPassword,
                newPassword
            });

        var text = await Read(res);

        if (res.IsSuccessStatusCode)
        {
            var data = JsonSerializer.Deserialize<AuthResponse>(
                text,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (data != null)
            {
                Token = data.token;

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        Token);
            }
        }

        return text;
    }

    private async Task<string> Read(HttpResponseMessage res)
    {
        var text = await res.Content.ReadAsStringAsync();

        return res.IsSuccessStatusCode
            ? text
            : $"ERROR {(int)res.StatusCode}: {text}";
    }
}

public class AuthResponse
{
    public string token { get; set; } = "";
}