using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Interfaces;
using RepairPC.DataAccess;
using RepairPC.Domain.Entity;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Prompt;

namespace RepairPC.RequestProcessingService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDbContextFactory<RepairPcContext> _dbContextFactory;
    private readonly IFileStorageService _fileStorageService;
    
    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory,
        IDbContextFactory<RepairPcContext> dbContextFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _dbContextFactory = dbContextFactory;
        _fileStorageService = scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IFileStorageService>();
    }
    
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Request? request = null;
            await using var dbContext = await _dbContextFactory
                .CreateDbContextAsync(stoppingToken);
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                using var questionProcessingService = scope.ServiceProvider
                    .GetRequiredService<IQuestionProcessingService>();

                if (!await questionProcessingService.IsReadyAsync(stoppingToken))
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                    continue;
                }


                request = await dbContext.Requests
                    .Include(x => x.Setup)
                    .Where(x => x.Status == RequestStatus.Pending)
                    .OrderBy(x => x.CreationDate)
                    .ThenBy(x => x.RequestId)
                    .FirstOrDefaultAsync(stoppingToken);

                if (request is null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                    continue;
                }

                await ProcessAsync(
                    request,
                    questionProcessingService,
                    dbContext,
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Request processing failed");
                request?.MarkFailed();
                await dbContext.SaveChangesAsync(stoppingToken);
                
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    private async Task ProcessAsync(
        Request request,
        IQuestionProcessingService questionProcessingService,
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        request.StartProcessing();
        await dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Starting processing request with id {RequestId}", request.RequestId);
        
        var promptQuestion = PromptGenerator.GenerateUserPrompt(request.QuestionBody, request.Setup.CpuName, request.Setup.GpuName);
        
        var imageUrls = await _fileStorageService
            .GetPresignedUrlsFromFolderAsync(request.RequestId.ToString(), cancellationToken);
        
        var answer = await questionProcessingService.SendMessageAsync(promptQuestion, imageUrls, cancellationToken);
        
        request.SetAnswer(answer);
        await dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Finished processing request with id {RequestId}", request.RequestId);
    }
}
