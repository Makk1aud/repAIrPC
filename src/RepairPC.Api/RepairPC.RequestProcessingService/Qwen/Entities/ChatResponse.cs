namespace RepairPC.RequestProcessingService.Qwen.Entities;

public sealed record ChatResponse(
    IReadOnlyList<ChatChoice> Choices);

public sealed record ChatChoice(
    ChatResponseMessage Message);

public sealed record ChatResponseMessage(
    string Content);