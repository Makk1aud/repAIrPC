using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Application.UseCases.Request.GetRequestByIdQuery;

internal sealed class GetRequestByIdQueryHandler : IRequestHandler<GetRequestByIdQuery, RequestForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public GetRequestByIdQueryHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<RequestForResponse> Handle(GetRequestByIdQuery request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var requestById =
            await dbContext.Requests
                .Include(x => x.Setup)
                .SingleOrDefaultAsync(x => x.RequestId == request.ReqeustId, cancellationToken)
            ?? throw new NotFoundException($"Request with id {request.ReqeustId} was not found");

        return requestById.ToRequestResponse();
    }
}