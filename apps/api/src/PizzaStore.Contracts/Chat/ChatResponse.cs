using System.ComponentModel;

namespace PizzaStore.Contracts.Chat;

public sealed record ChatResponse(
    [property: Description("The assistant's reply to the customer's message")] string Reply);