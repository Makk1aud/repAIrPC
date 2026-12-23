namespace RepairPC.RequestProcessingService.Qwen.Entities;

public class HealthResponse
{
    public string? Status { get; init; }
    
    public bool IsSuccess => string.Equals(Status, "ok", StringComparison.OrdinalIgnoreCase);
}
