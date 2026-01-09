using AIDemoApp.Shared.Services;
using Microsoft.Extensions.AI;

namespace AIDemoApp.Web.Services;


public class WebJokeAssistant(IChatClient chat) : IJokeAssistant
{
    public async Task<string> GetJokeAsync(string subject)
    {

        // The AI will now actually process this string and generate a joke
        return (await chat.GetResponseAsync($"Give me a joke about {subject}.")).Text;
    }
}