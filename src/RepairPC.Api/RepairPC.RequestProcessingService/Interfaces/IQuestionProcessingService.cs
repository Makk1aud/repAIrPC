namespace RepairPC.RequestProcessingService.Interfaces;

public interface IQuestionProcessingService : IDisposable
{
    public Task<bool> IsReadyAsync(CancellationToken cancellationToken);

    public Task<string> SendMessageAsync(
        string message,
        IReadOnlyCollection<string> imageUrls,
        CancellationToken cancellationToken);
}