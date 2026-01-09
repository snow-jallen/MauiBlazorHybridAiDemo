
namespace AIDemoApp.Shared.Services;

public interface IJokeAssistant
{
    Task<string> GetJokeAsync(string subject);
}