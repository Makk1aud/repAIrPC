using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Domain.Entity;

namespace RepairPC.Application.Mapper;

public static class DomainToDtoMappers
{
    extension(Setup setup)
    {
        public SetupResponse ToSetupResponse() =>
            new SetupResponse(setup.SetupId, setup.GpuName, setup.CpuName);
    }

    extension(SetupForManipulation setupForManipulation)
    {
        public Setup ToSetup() =>
            new Setup()
            {
                GpuName = setupForManipulation.GpuName,
                CpuName = setupForManipulation.CpuName
            };

        public Setup ToSetup(Setup updatingSetup)
        {
            updatingSetup.GpuName = setupForManipulation.GpuName;
            updatingSetup.CpuName = setupForManipulation.CpuName;
            return updatingSetup;
        }
    }
}