using MediatR;
using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.UseCases.Setup.GetSetupById;

public class GetSetupByIdQuery : IRequest<SetupResponse>
{
    public required Guid SetupId { get; set; }
}