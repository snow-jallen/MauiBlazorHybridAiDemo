using AIDemoApp.Web.Components;
using AIDemoApp.Shared.Services;
using AIDemoApp.Web.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddChatClient(new OllamaApiClient(new Uri("http://localhost:11434/"), "gemma3:4b"));

// Add device-specific services used by the AIDemoApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddTransient<IJokeAssistant, WebJokeAssistant>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(AIDemoApp.Shared._Imports).Assembly);

app.MapGet("/api/joke", async (IJokeAssistant jokeAssistant, string subject) =>
{
    return await jokeAssistant.GetJokeAsync(subject);
});

app.Run();
