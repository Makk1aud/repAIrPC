using System.Text.Json.Serialization;

namespace RepairPC.RequestProcessingService.Qwen.Entities;

public sealed record ChatRequest
{
    public required string Model { get; init; }

    public required IReadOnlyCollection<ChatMessage> Messages { get; init; }

    public bool Stream { get; init; } = false;

    public double Temperature { get; init; } = 0.2;

    [JsonPropertyName("max_tokens")]
    public int MaxTokens { get; init; } = 2048;
}

public sealed record ChatMessage(
    string Role,
    IReadOnlyCollection<MessageContent> Content);