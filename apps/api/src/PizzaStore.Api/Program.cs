using PizzaStore.Api.Endpoints;
using PizzaStore.Core;
using PizzaStore.Data;
using Google.GenAI;
using Microsoft.Extensions.AI;
using PizzaStore.Api.Chat;

var builder = WebApplication.CreateBuilder(args);

var gemini = builder.Configuration.GetSection("Gemini");

builder.Services.AddChatClient(_ =>
{
    var apiKey = gemini["ApiKey"] ?? throw new InvalidOperationException(
    "Gemini:ApiKey is not set. Run: dotnet user-secrets set \"Gemini:ApiKey\" <key> --project apps/api/src/PizzaStore.Api");
    var model = gemini["Model"] ?? throw new InvalidOperationException(
        "Gemini:Model is not set in appsettings.json.");


    return new Client(apiKey: apiKey).AsIChatClient(model);

});

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services
    .AddSingleton<IChatService, ChatService>();
builder.Services
    .AddCore()
    .AddData(builder.Configuration);


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthEndpoints();
app.MapChatEndpoints();

app.Run();
