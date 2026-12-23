using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using RepairPC.Application.Interfaces;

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
        var fullFilePath = CreateMinioFullPath(requestId, fileName);
        if (await IsFileExistAsync(fullFilePath, cancellationToken))
            throw new Exception("File is already uploaded");

        try
        {
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(fullFilePath)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length);
            
            await _minioClient.PutObjectAsync(putObjectArgs, cancellationToken);
        }
        catch (Exception e)
        {
            throw;
        }
        
    }

    public async Task DownloadFileAsync(string requestId, string fileName, Stream destination, CancellationToken cancellationToken)
    {
        var fullFilePath = CreateMinioFullPath(requestId, fileName);
        if (!await IsFileExistAsync(fullFilePath, cancellationToken))
            throw new Exception("File is already uploaded");
        
        try
        {
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(fullFilePath)
                .WithCallbackStream((stream, ct) =>
                    stream.CopyToAsync(destination, ct));
            
            await _minioClient.GetObjectAsync(getObjectArgs, cancellationToken);
        }
        catch (Exception e)
        {
            throw;
        }
    }

    public async Task<IReadOnlyCollection<string>> GetPresignedUrlsFromFolderAsync(string requestId, CancellationToken cancellationToken)
    {
        var args = new ListObjectsArgs()
            .WithBucket(_minioOptions.Bucket)
            .WithPrefix($"{requestId}/")
            .WithRecursive(true);

        var urls = new List<string>();

        await foreach (var item in _minioClient.ListObjectsEnumAsync(args, cancellationToken))
        {
            if (item.IsDir)
                continue;

            var presignedArgs = new PresignedGetObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(item.Key)
                .WithExpiry(300);

            var url = await _minioClient
                .PresignedGetObjectAsync(presignedArgs);

            urls.Add(url);
        }

        return urls;
    }

    private async Task<bool> IsFileExistAsync(string fileName, CancellationToken cancellationToken)
    {
        try
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(_minioOptions.Bucket)
                .WithObject(fileName);
            
            await _minioClient.StatObjectAsync(statObjectArgs, cancellationToken);
            return true;
        }
        catch (MinioException e)
        {
            return false;
        }
    }

    private static string CreateMinioFullPath(string requestId, string fileName) =>
        $"{requestId}/{fileName}";
}