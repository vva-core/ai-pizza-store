using Microsoft.Extensions.AI;
using ChatRequest = PizzaStore.Contracts.Chat.ChatRequest;
using ChatResponse = PizzaStore.Contracts.Chat.ChatResponse;


namespace PizzaStore.Api.Chat;

public sealed class ChatService(IChatClient chatClient) : IChatService
{
    public async Task<ChatResponse> SendAsync(ChatRequest request, CancellationToken ct)
    {
        var resp = await chatClient.GetResponseAsync(request.Message);

        return new ChatResponse(resp.Text);
    }
}