using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.GetRequestByIdQuery;

public class GetRequestByIdQuery : IRequest<RequestForResponse>
{
    public required Guid ReqeustId { get; set; }
}