using MediatR;

namespace RepairPC.Application.UseCases.Request.DeleteRequestCommand;

public class DeleteRequestCommand : IRequest
{
    public required Guid ReqeustId { get; set; }
}