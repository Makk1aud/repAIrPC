using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Interfaces;
using RepairPC.Application.Mapper;
using RepairPC.DataAccess;

namespace RepairPC.Application.UseCases.Request.AddRequestCommand;

internal sealed class AddRequestCommandHandler : IRequestHandler<AddRequestCommand, RequestForResponse>
{
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;
    private readonly IFileStorageService _fileStorageService;

    public AddRequestCommandHandler(IDbContextFactory<RepairPcContext> dbContextFactory, IFileStorageService fileStorageService)
    {
        _dbContextFactory = dbContextFactory;
        _fileStorageService = fileStorageService;
    }

    public async Task<RequestForResponse> Handle(AddRequestCommand request, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var setup = await dbContext.Setups
                            .SingleOrDefaultAsync(x => x.SetupId == request.RequestForCreation.SetupId, cancellationToken)
                        ?? throw new Exception($"Setup with id {request.RequestForCreation.SetupId} was not found");
            
            var requestForCreation = request.RequestForCreation.ToRequest();
            
            var createdRequest = await dbContext.Requests.AddAsync(requestForCreation, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            
            if(request.Files is not null)
                await UploadFilesToStorage(createdRequest.Entity.RequestId, request.Files, cancellationToken);
            
            await transaction.CommitAsync(cancellationToken);
            return requestForCreation.ToRequestResponse();
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task UploadFilesToStorage(Guid requestId, IFormFileCollection files, CancellationToken cancellationToken)
    {
        foreach (var file in files)
        {
            await using var fileStream = file.OpenReadStream();
            await _fileStorageService.UploadFileAsync(
                requestId.ToString(),
                ChangeToRandomFileName(file.FileName),
                fileStream,
                cancellationToken);
        }
    }

    private static string ChangeToRandomFileName(string fileName) =>
        $"{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}";
}