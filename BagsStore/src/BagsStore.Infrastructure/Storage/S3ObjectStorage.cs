using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using BagsStore.Domain.Abstractions;

namespace BagsStore.Infrastructure.Storage;

public sealed class ObjectStorageOptions
{
    public const string Section ="ObjectStorage";
    public string ServiceUrl { get; set; } = "http://localhost:9000"; // MinIO default URL
    public string AccessKey { get; set; } ="minio";
    public string SecretKey {get; set;} ="minio_dev_password";
    public string Bucket {get; set;}="bags-store";
}

/// <summary>Presigned direct uploads: the browser Puts to stroge, the API never proxies the image bytes.</Summary>

public sealed class S3ObjectStorage(IAmazonS3 s3Client, IOptions<ObjectStorageOptions> options): IObjectStorage
{
    public string CreateUploadUrl(string Key, string contentType, TimeSpan lifetime) =>
        s3Client.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = options.Value.Bucket,
            Key = Key,
            Verb = HttpVerb.PUT,
            ContentType = contentType,
            Expires = DateTime.UtcNow.Add(lifetime)
        });

    public Task DeleteAsync(string key, CancellationToken ct) =>
    s3Client.DeleteObjectAsync(options.Value.Bucket, key, ct);
}
