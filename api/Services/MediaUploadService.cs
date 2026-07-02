using System.Data;
using Cloudflare.NET.R2;
using Cloudflare.NET.R2.Models;

namespace api.Services
{
    public class MediaUploadService : IMediaUploadService
    {
        private readonly IR2Client _r2;
        private const string Bucket ="memoqr";
        private string[] AllowedMedia = new[] { "image/jpeg", "image/png", "image/webp", "video/mp4" };
        public MediaUploadService(IR2Client r2Client)
        {
            _r2=r2Client;
        }
        public string GenerateUploadUrl(Guid EventId,Guid MediaId,long ContentLength,string ContentType)
        {
            if (!AllowedMedia.Contains(ContentType))
            {
                throw new ArgumentException("Niedozwolony typ pliku");
            }
            var extenstion = ContentType.Split('/')[1];
            var key = $"events/{EventId}/{MediaId}.{extenstion}";
            var url = _r2.CreatePresignedPutUrl(Bucket,new PresignedPutRequest
                (Key:key,
                ExpiresAfter: TimeSpan.FromMinutes(10),
                ContentType:ContentType,
                ContentLength: ContentLength
                
                ));
            return url;
        } 
    }
}