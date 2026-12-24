using Microsoft.EntityFrameworkCore;
using RepairPC.Application.Interfaces;
using RepairPC.DataAccess;
using RepairPC.Domain.Entity;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Prompt;

namespace RepairPC.RequestProcessingService;

public class Worker(
    ILogger<Worker> logger,
    IServiceScopeFactory scopeFactory,
    IDbContextFactory<RepairPcContext> dbContextFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();

                var questionProcessingService = scope.ServiceProvider
                    .GetRequiredService<IQuestionProcessingService>();

                if (!await questionProcessingService.IsReadyAsync(stoppingToken))
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                    continue;
                }

                await using var dbContext = await dbContextFactory
                    .CreateDbContextAsync(stoppingToken);

                var request = await dbContext.Requests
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
                    scope,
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
                logger.LogError(ex, "Request processing failed");

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    private async Task ProcessAsync(
        Request request,
        IQuestionProcessingService questionProcessingService,
        AsyncServiceScope scope,
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        request.StartProcessing();
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Starting processing request with id {RequestId}", request.RequestId);
        
        var promptQuestion = PromptGenerator.GenerateUserPrompt(request.QuestionBody, request.Setup.CpuName, request.Setup.GpuName);
        
        using var storageService = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
        var imageUrls = await storageService
            .GetPresignedUrlsFromFolderAsync(request.RequestId.ToString(), cancellationToken);
        
        var answer = await questionProcessingService.SendMessageAsync(promptQuestion, imageUrls, cancellationToken);
        
        request.SetAnswer(answer);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Finished processing request with id {RequestId}", request.RequestId);
    }
}
