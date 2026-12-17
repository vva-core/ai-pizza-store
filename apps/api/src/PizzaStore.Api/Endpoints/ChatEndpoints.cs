using PizzaStore.Api.Chat;
using PizzaStore.Contracts.Chat;

namespace PizzaStore.Api.Endpoints;

public static class ChatEndpoints
{
    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/chat", async (ChatRequest request, IChatService chatService, CancellationToken ct) =>
        {
            return await chatService.SendAsync(request, ct);
        })
        .WithName("Chat")
        .Produces<ChatResponse>()
        .ProducesValidationProblem();


        return app;
    }
}