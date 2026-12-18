using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Request.GetListOfRequests;

internal sealed class GetListOfRequestsQueryHandler : IRequestHandler<GetListOfRequestsQuery, IReadOnlyCollection<RequestForResponse>>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public GetListOfRequestsQueryHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<IReadOnlyCollection<RequestForResponse>> Handle(
        GetListOfRequestsQuery request,
        CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var listOfRequests = await dbContext.Requests
            .Include(x => x.Setup)
            .Select(x => x.ToRequestResponse())
            .ToListAsync(cancellationToken);
        
        return listOfRequests;
    }
}