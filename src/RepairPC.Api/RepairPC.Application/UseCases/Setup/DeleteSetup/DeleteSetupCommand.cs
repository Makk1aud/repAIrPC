using MediatR;

namespace RepairPC.Application.UseCases.Setup.DeleteSetup;

public class DeleteSetupCommand : IRequest
{
    public Guid SetupId { get; set; }
}