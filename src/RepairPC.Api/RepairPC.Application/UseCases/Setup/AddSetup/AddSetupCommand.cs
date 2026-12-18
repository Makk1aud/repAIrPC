using MediatR;
using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.UseCases.Setup.AddSetup;

public class AddSetupCommand : IRequest<SetupForResponse>
{
    public required SetupForManipulation SetupForManipulation { get; set; }
}