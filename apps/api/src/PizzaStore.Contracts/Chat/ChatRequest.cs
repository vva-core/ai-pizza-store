using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PizzaStore.Contracts.Chat;

public sealed record ChatRequest
{
    [Description("The customer's chat message")]
    [Required, MaxLength(500)]
    public string Message { get; init; } = string.Empty;
}