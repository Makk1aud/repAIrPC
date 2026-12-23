namespace RepairPC.RequestProcessingService;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogDebug("Worker heartbeat");

            await Task.Delay(1000, stoppingToken);
        }
    }
}
