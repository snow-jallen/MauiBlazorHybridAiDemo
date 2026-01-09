using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;
using OllamaSharp;

var builder = Host.CreateApplicationBuilder(args);
// Register the Ollama Client, local instance
builder.Services.AddChatClient(new OllamaApiClient(new Uri("http://localhost:11434/"), "gemma3:4b"));



// register the JokeAssistant
builder.Services.AddTransient<JokeAssistant>();

using IHost host = builder.Build();

var assistant = host.Services.GetRequiredService<JokeAssistant>();
await assistant.RunAsync();

public class JokeAssistant(IChatClient chat)
{
    public async Task RunAsync()
    {
        Console.WriteLine("Ollama: Enter a subject for a REAL AI response:");
        string? subject = Console.ReadLine();

        // The AI will now actually process this string and generate a joke
        var response = await chat.GetResponseAsync($"Give me a joke about {subject}.");

        Console.WriteLine($"\nResponse: {response.Text}");
    }
}