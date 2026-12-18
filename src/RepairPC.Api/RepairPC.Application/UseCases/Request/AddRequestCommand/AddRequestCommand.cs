using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.AddRequestCommand;

public class AddRequestCommand : IRequest<RequestForResponse>
{
    public RequestForCreation RequestForCreation { get; set; }
}