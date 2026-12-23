using MediatR;
using Microsoft.AspNetCore.Http;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.AddRequestCommand;

public class AddRequestCommand : IRequest<RequestForResponse>
{
    public required RequestForCreation RequestForCreation { get; init; }
    
    public IFormFileCollection? Files { get; init; }
}