using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.GetRequestByIdQuery;

public class GetRequestByIdQuery : IRequest<RequestForResponse>
{
    public Guid ReqeustId { get; set; }
}