namespace RepairPC.Infrastructure.Minio;

public record MinioOptions
{
    public const string SectionName = "Minio";
    
    public required string Bucket { get; init; }
    
    public required string Endpoint { get; init; }
    
    public required string AccessKey { get; init; }
    
    public required string SecretKey { get; init; }
    
    public required bool Secure { get; init; }
}