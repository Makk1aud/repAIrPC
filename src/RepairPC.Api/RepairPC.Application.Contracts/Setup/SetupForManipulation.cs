using System.ComponentModel.DataAnnotations;

namespace RepairPC.Application.Contracts.Setup;

public record class SetupForManipulation(
    [MaxLength(128)] string GpuName,
    [MaxLength(128)] string CpuName);
