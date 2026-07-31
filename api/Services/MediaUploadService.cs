using System.Data;
using api.Helpers;
using api.Models.Dtos;
using Cloudflare.NET.R2;
using Cloudflare.NET.R2.Models;

namespace api.Services
{
    public class MediaUploadService : IMediaUploadService
    {
        private readonly IR2Client _r2;

        private readonly IServiceProvider _serviceProvider;
        private const string Bucket ="memoqr";
        private string[] AllowedMedia = new[] { "image/jpeg", "image/png", "image/webp", "video/mp4" };
        public MediaUploadService(IR2Client r2Client,IServiceProvider eventService)
        {
            _serviceProvider = eventService;
            _r2=r2Client;
        }
        public async Task<string?> InsertCodeQr(byte[] qr,Guid EventId)
        {
            var key = $"qr-codes/{EventId}.png";
            var stream = new MemoryStream(qr);
            await _r2.UploadAsync(Bucket,key,stream,qr.Length);
            return "https://pub-f3305ea1ccfd4a74acd856c2877eade8.r2.dev/" + key;
        }
        public async Task<ResponseDto<string?>> GenerateUploadUrl(Guid EventId,Guid MediaId,long ContentLength,string ContentType)
        {
            if (!AllowedMedia.Contains(ContentType))
            {
                throw new ArgumentException("Niedozwolony typ pliku");
            }
            var IsPhoto = ContentType.Contains("image");
            var _eventService = _serviceProvider.GetRequiredService<IEventService>();
            var responseService = await _eventService.CheckIfCanUploadMedia(EventId,IsPhoto,new CancellationToken());
            if (responseService.Success == false)
            {
                return ResponseHelper.GenerateResponse<string?>(null,responseService.Message,false);
            }
            var extenstion = ContentType.Split('/')[1];
            var key = $"events/{EventId}/{MediaId}.{extenstion}";
            var url = _r2.CreatePresignedPutUrl(Bucket,new PresignedPutRequest
                (Key:key,
                ExpiresAfter: TimeSpan.FromMinutes(10),
                ContentType:ContentType,
                ContentLength: ContentLength
                
                ));
            return ResponseHelper.GenerateResponse<string?>(url,"success",true);
        } 
    }
}