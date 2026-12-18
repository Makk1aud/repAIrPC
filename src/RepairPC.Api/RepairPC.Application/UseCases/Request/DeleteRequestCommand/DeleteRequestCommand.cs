using MediatR;

namespace RepairPC.Application.UseCases.Request.DeleteRequestCommand;

public class DeleteRequestCommand : IRequest
{
    public Guid ReqeustId { get; set; }
}