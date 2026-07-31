using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public class MediaService : IMediaService
    {
        private readonly IMediaDbService _mediaDbService;
        private readonly IServiceProvider _serviceProvider;
        private ILogger<MediaService> _logger;
        public MediaService(IMediaDbService mediaDbService,IServiceProvider eventService,ILogger<MediaService> logger)
        {
            _serviceProvider=eventService;
            _logger=logger;
            _mediaDbService=mediaDbService;
        }
        public async Task<ResponseDto<List<MediaDto>>> GetMediaForUserOrUserAgentAsync(Guid AddedById,Guid EventId,CancellationToken ct)
        {
            _logger.LogInformation($"event Id {EventId}");
            var medias = await _mediaDbService.GetMediaByAddedIdAsync(AddedById,EventId,ct);
            var mediasDto = medias.Select(p=>new MediaDto(p.Id,p.FileUrl)).ToList();
            return ResponseHelper.GenerateResponse<List<MediaDto>>(mediasDto,"success",true,false);
        }
        public async Task<ResponseDto<List<MediaDto>>> GetMediaForEventAsync(Guid EventId, CancellationToken ct)
        {
            var medias = await _mediaDbService.GetMediaByEventIdAsync(EventId,ct);
            var mediasDto = medias.Select(p=>new MediaDto(p.Id,p.FileUrl)).ToList();
            return ResponseHelper.GenerateResponse<List<MediaDto>>(mediasDto,"success",true,false);

        }

        public async Task<ResponseDto<bool?>> UploadDoneFile(UploadDoneDto dto)
        {
            var urlTab= dto.FileUrl.Split("/");
            var mediaName=urlTab[urlTab.Length-1];
            var eventId=urlTab[urlTab.Length-2];
            var MediaId = Guid.Parse(mediaName.Split(".")[0]);
            var res = await _mediaDbService.InsertNewMedia(MediaId,Guid.Parse(eventId),dto.FileUrl,dto.AddedById);
            return ResponseHelper.GenerateResponse<bool?>(null,"idk",res,false);

        }
        public async Task<ResponseDto<bool?>> ChangeVisability(Guid MediaId,Guid UserId,CancellationToken ct)
        {
            var Media = await _mediaDbService.GetMediaByIdAsync(MediaId,ct);
            if (Media == null)
            {
                return ResponseHelper.GenerateResponse<bool?>(null,"failed",false,false);
            }
            var eventService = _serviceProvider.GetRequiredService<IEventService>();
            var IsUserOwner = await eventService.IsUserOwnerEventAsync(UserId,Media.PartyEventId,ct);
            if (!IsUserOwner.Success)
            {
                return ResponseHelper.GenerateResponse<bool?>(null,"failed",false,false);
            }
            var success = await _mediaDbService.EditVisibility(MediaId,ct);
            return ResponseHelper.GenerateResponse<bool?>(null,success!=null ? "success" : "failed",success!=null,false);

        }
        
    }
}