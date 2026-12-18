using MediatR;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Setup.AddSetup;

internal sealed class AddSetupCommandHandler : IRequestHandler<AddSetupCommand, SetupForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;

    public AddSetupCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<SetupForResponse> Handle(AddSetupCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var setup = request.SetupForManipulation.ToSetup();
        
        await dbContext.Setups.AddAsync(setup, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return setup.ToSetupResponse();
    }
}