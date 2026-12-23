namespace RepairPC.RequestProcessingService.Qwen.Entities;

public class HealthResponse
{
    public string Status { get; init; }
    
    public bool IsSuccess => Status.Equals("ok", StringComparison.InvariantCultureIgnoreCase);
}