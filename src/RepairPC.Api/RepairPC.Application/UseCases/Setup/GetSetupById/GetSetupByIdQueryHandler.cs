using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Application.UseCases.Setup.GetSetupById;

internal sealed class GetSetupByIdQueryHandler : IRequestHandler<GetSetupByIdQuery, SetupForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public GetSetupByIdQueryHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<SetupForResponse> Handle(GetSetupByIdQuery setupQuery, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var setup = await dbContext.Setups
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.SetupId == setupQuery.SetupId, cancellationToken)
            ?? throw new NotFoundException($"Setup with id {setupQuery.SetupId} was not found");

        return setup.ToSetupResponse();
    }
}