using System.ComponentModel;

namespace PizzaStore.Contracts.Chat;

public sealed record ChatResponse(
    [property: Description("Claude's reply to the customer's message")] string Reply);