using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Request.AddRequestCommand;

internal sealed class AddRequestCommandHandler : IRequestHandler<AddRequestCommand, RequestForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public AddRequestCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<RequestForResponse> Handle(AddRequestCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var setup = await dbContext.Setups
                        .SingleOrDefaultAsync(x => x.SetupId == request.RequestForCreation.SetupId, cancellationToken)
                    ?? throw new Exception($"Setup with id {request.RequestForCreation.SetupId} was not found");
        
        var requestForCreation = request.RequestForCreation.ToRequest();
        
        await dbContext.Requests.AddAsync(requestForCreation, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        return requestForCreation.ToRequestResponse();
    }
}