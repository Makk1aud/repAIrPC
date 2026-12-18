using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.UpdateRequestCommand;

public class UpdateRequestCommand : IRequest<RequestForCreation>, IRequest<RequestForResponse>
{
    public Guid ReqeustId { get; set; }
    
    public RequestForUpdate RequestForUpdate { get; set; }
}