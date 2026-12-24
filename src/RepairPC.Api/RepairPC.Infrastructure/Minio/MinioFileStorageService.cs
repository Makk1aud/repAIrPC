using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using RepairPC.Application.Interfaces;
using RepairPC.Shared.Exceptions;

namespace RepairPC.Infrastructure.Minio;

internal sealed class MinioFileStorageService : IFileStorageService
{
    private readonly IMinioClient _minioClient;
    private readonly MinioOptions _minioOptions;

    public MinioFileStorageService(IMinioClient minioClient, IOptions<MinioOptions> minioOptions)
    {
        _minioClient = minioClient;
        _minioOptions = minioOptions.Value;
    }

    public async Task UploadFileAsync(string requestId, string fileName, Stream fileStream, CancellationToken cancellationToken)
    {
        try
        {
            var fullFilePath = CreateMinioFullPath(requestId, fileName);
            if (await FileExistsAsync(fullFilePath, cancellationToken))
                throw new ConflictException("The file already exists.");

            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(fullFilePath)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length);
            
            await _minioClient.PutObjectAsync(putObjectArgs, cancellationToken);
        }
        catch (Exception ex) when (IsStorageFailure(ex, cancellationToken))
        {
            throw new DependencyUnavailableException("File storage failed to upload the file.", ex);
        }
    }

    public async Task DownloadFileAsync(string requestId, string fileName, Stream destination, CancellationToken cancellationToken)
    {
        try
        {
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(CreateMinioFullPath(requestId, fileName))
                .WithCallbackStream((stream, ct) =>
                    stream.CopyToAsync(destination, ct));
            
            await _minioClient.GetObjectAsync(getObjectArgs, cancellationToken);
        }
        catch (ObjectNotFoundException)
        {
            throw new NotFoundException("The file was not found.");
        }
        catch (Exception ex) when (IsStorageFailure(ex, cancellationToken))
        {
            throw new DependencyUnavailableException("File storage failed to download the file.", ex);
        }
    }

    public async Task<IReadOnlyCollection<string>> GetPresignedUrlsFromFolderAsync(string requestId, CancellationToken cancellationToken)
    {
        var args = new ListObjectsArgs()
            .WithBucket(_minioOptions.Bucket)
            .WithPrefix($"{requestId}/")
            .WithRecursive(true);

        var urls = new List<string>();

        try
        {
            await foreach (var item in _minioClient.ListObjectsEnumAsync(args, cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (item.IsDir)
                    continue;

                var presignedArgs = new PresignedGetObjectArgs()
                    .WithBucket(_minioOptions.Bucket)
                    .WithObject(item.Key)
                    .WithExpiry(300);

                urls.Add(await _minioClient.PresignedGetObjectAsync(presignedArgs));
            }
        }
        catch (Exception ex) when (IsStorageFailure(ex, cancellationToken))
        {
            throw new DependencyUnavailableException("File storage failed to provide attachment links.", ex);
        }

        return urls;
    }

    private static bool IsStorageFailure(Exception exception, CancellationToken cancellationToken) =>
        exception is MinioException or HttpRequestException or TimeoutException ||
        exception is OperationCanceledException && !cancellationToken.IsCancellationRequested;

    private async Task<bool> FileExistsAsync(string fileName, CancellationToken cancellationToken)
    {
        try
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(fileName);
            
            await _minioClient.StatObjectAsync(statObjectArgs, cancellationToken);
            return true;
        }
        catch (ObjectNotFoundException)
        {
            return false;
        }
    }

    private static string CreateMinioFullPath(string requestId, string fileName) =>
        $"{requestId}/{fileName}";

    public void Dispose()
    {
        _minioClient.Dispose();
    }
}
