using MediatR;
using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.UseCases.Setup.GetSetupById;

public class GetSetupByIdQuery : IRequest<SetupForResponse>
{
    public required Guid SetupId { get; set; }
}