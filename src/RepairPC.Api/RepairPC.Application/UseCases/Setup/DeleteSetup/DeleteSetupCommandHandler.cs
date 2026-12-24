using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.DataAccess;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Application.UseCases.Setup.DeleteSetup;

internal sealed class DeleteSetupCommandHandler : IRequestHandler<DeleteSetupCommand>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public DeleteSetupCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task Handle(DeleteSetupCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var setupForDelete = await dbContext.Setups
            .SingleOrDefaultAsync(x => x.SetupId == request.SetupId, cancellationToken)
            ?? throw new NotFoundException($"Setup with id {request.SetupId} was not found");
        
        dbContext.Setups.Remove(setupForDelete);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}