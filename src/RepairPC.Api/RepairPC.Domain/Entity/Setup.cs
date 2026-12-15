namespace RepairPC.Domain.Entity;

public class Setup
{
    public Guid SetupId { get; set; }
    public required string GpuName { get; set; }
    public required string CpuName { get; set; }
}