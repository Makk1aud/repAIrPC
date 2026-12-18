using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Setup.UpdateSetup;

internal sealed class UpdateSetupCommandHandler : IRequestHandler<UpdateSetupCommand, SetupForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public UpdateSetupCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<SetupForResponse> Handle(UpdateSetupCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var updatedSetup = await dbContext.Setups
            .SingleOrDefaultAsync(x => x.SetupId == request.SetupId, cancellationToken)
            ?? throw new Exception($"Setup with id {request.SetupId} not found");

        request.SetupForManipulation.ToSetup(updatedSetup);
        await dbContext.SaveChangesAsync(cancellationToken);
        return updatedSetup.ToSetupResponse();
    }
}