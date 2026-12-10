using System.Security.Cryptography;
using System.Text;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;


namespace BagsStore.Infrastructure.Storage;

public sealed class CloudinaryOptions
{
    public const string  Section = "Cloudinary";
    public string CloudName {get; set;} = "";
    public string ApiKey {get; set;} = "";
    public string ApiSecret {get; set;} = "";
    public string AllowedFormats {get; set;} = "jpg,jpeg,png";
}


    /// <summary>
/// Signed direct uploads: the browser POSTs the file to Cloudinary, the API never proxies image bytes.
/// Delivery needs no worker: Cloudinary resizes, crops and converts to WebP/AVIF on demand through the URL
/// (see CdnOptions in the Api project).
/// </summary>
    public sealed class CloudinaryImageStorage(Cloudinary cloudinary, IOptions<CloudinaryOptions> options, TimeProvider clock) : IImageStorage
    {
        // Cloudinary's rule: take every field the browser will POST EXCEPT file, cloud_name, resource_type and api_key;
        // sort by name; join as name=value with '&'; append the API secret with no separator; hash (SHA-1 or SHA-256).
        // Here: allowed_formats < public_id < timestamp. The browser must send exactly these values.
        public ImageUploadTicket CreateUploadTicket(string publicId)
        {
            var o = options.Value;
            var timestamp = clock.GetUtcNow().ToUnixTimeSeconds();
            var toSign = $"allowed_formats={o.AllowedFormats}&public_id={publicId}&timestamp={timestamp}";
            var signature = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(toSign + o.ApiSecret)));
            
            return new ImageUploadTicket(
                UploadUrl: $"https://api.cloudinary.com/v1_1/{o.CloudName}/image/upload",
                ApiKey: o.ApiKey,
                Timestamp: timestamp,
                Signature: signature,
                PublicId: publicId,
                AllowedFormats: o.AllowedFormats
            );
        }

        public async Task<bool> DeleteAsync(string publicId, CancellationToken ct)
        {
              ct.ThrowIfCancellationRequested();
              var result = await cloudinary.DestroyAsync(new DeletionParams(publicId) { Invalidate = true });
              return string.Equals(result.Result, "ok", StringComparison.OrdinalIgnoreCase);
        }
    }
