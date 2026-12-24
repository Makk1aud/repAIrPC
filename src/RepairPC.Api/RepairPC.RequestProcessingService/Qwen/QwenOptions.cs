namespace RepairPC.RequestProcessingService.Qwen;

public sealed class QwenOptions
{
    public const string SectionName = "Qwen";
    
    public required string BaseUrl { get; init; }
    public required string ModelName { get; init; }
}