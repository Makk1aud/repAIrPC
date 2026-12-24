namespace RepairPC.Application.Interfaces;

public interface IFileStorageService : IDisposable
{
    public Task UploadFileAsync(string requestId, string fileName, Stream fileStream, CancellationToken cancellationToken);
    
    public Task DownloadFileAsync(string requestId, string fileName, Stream destination, CancellationToken cancellationToken);
    
    public Task<IReadOnlyCollection<string>> GetPresignedUrlsFromFolderAsync(string requestId, CancellationToken cancellationToken);
}