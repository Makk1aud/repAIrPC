using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.UpdateRequestCommand;

public class UpdateRequestCommand : IRequest<RequestForResponse>
{
    public required Guid ReqeustId { get; set; }
    
    public required RequestForUpdate RequestForUpdate { get; set; }
}