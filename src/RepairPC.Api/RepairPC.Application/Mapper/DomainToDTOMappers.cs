using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Domain.Entity;

namespace RepairPC.Application.Mapper;

public static class DomainToDTOMappers
{
    extension(Setup setup)
    {
        public SetupResponse ToSetupResponse() =>
            new SetupResponse(setup.SetupId, setup.GpuName, setup.CpuName);
    }
}