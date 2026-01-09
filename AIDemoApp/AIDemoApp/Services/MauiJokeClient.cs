using AIDemoApp.Shared.Services;

namespace AIDemoApp.Services;

public class MauiJokeClient(IHttpClientFactory httpClientFactory) : IJokeAssistant
{
    public async Task<string> GetJokeAsync(string subject)
    {
        var httpClient = httpClientFactory.CreateClient("aidemoapp-web");
        return await httpClient.GetStringAsync($"/api/joke?subject={Uri.EscapeDataString(subject)}");
    }
}