using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.DataAccess;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Application.UseCases.Request.DeleteRequestCommand;

internal sealed class DeleteRequestCommandHandler : IRequestHandler<DeleteRequestCommand>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public DeleteRequestCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task Handle(DeleteRequestCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var requestForDelete = await dbContext.Requests
            .SingleOrDefaultAsync(r => r.RequestId == request.ReqeustId, cancellationToken)
            ?? throw new NotFoundException($"Request with id {request.ReqeustId} was not found");
        
        dbContext.Requests.Remove(requestForDelete);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}