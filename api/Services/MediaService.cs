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
        public MediaService(IMediaDbService mediaDbService)
        {
            _mediaDbService=mediaDbService;
        }
        public async Task<ResponseDto<List<MediaDto>>> GetMediaForUserOrUserAgentAsync(Guid AddedById,Guid EventId,CancellationToken ct)
        {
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

        
    }
}