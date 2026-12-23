using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Application.UseCases.Request.UpdateRequestCommand;

internal sealed class UpdateRequestCommandHandler : IRequestHandler<UpdateRequestCommand, RequestForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public UpdateRequestCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<RequestForResponse> Handle(UpdateRequestCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var requestForUpdate =
            await dbContext.Requests.SingleOrDefaultAsync(x => x.RequestId == request.ReqeustId, cancellationToken)
            ?? throw new NotFoundException($"Request with id {request.ReqeustId} was not found");
        
        var setup = await dbContext.Setups
            .SingleOrDefaultAsync(x => x.SetupId == request.RequestForUpdate.SetupId, cancellationToken)
            ?? throw new NotFoundException($"Setup with id {request.RequestForUpdate.SetupId} was not found");

        request.RequestForUpdate.ToRequest(requestForUpdate);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        return requestForUpdate.ToRequestResponse();
    }
}