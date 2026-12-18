using MediatR;
using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.UseCases.Setup.UpdateSetup;

public class UpdateSetupCommand : IRequest<SetupForResponse>
{
    public Guid SetupId { get; set; }
    public SetupForManipulation SetupForManipulation { get; set; }
}