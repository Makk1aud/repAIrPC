namespace RepairPC.Application.Contracts.Setup;

public record SetupResponse(Guid SetupId, string GpuName, string CpuName);