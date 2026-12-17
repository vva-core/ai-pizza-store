using PizzaStore.Contracts.Chat;

namespace PizzaStore.Api.Chat;

public interface IChatService
{
    Task<ChatResponse> SendAsync(ChatRequest request, CancellationToken ct);
}