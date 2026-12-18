using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Setup.GetListOfSetups;

internal sealed class GetListOfSetupsQueryHandler : IRequestHandler<GetListOfSetupsQuery, IReadOnlyCollection<SetupForResponse>>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public GetListOfSetupsQueryHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }


    public async Task<IReadOnlyCollection<SetupForResponse>> Handle(GetListOfSetupsQuery request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var listOfSetups = await dbContext.Setups
            .AsNoTracking()
            .Select(x => x.ToSetupResponse())
            .ToListAsync(cancellationToken);
        return listOfSetups;
    }
}