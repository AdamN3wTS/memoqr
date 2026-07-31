using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IMediaService
    {
        public Task<ResponseDto<bool?>> UploadDoneFile(UploadDoneDto dto);
        public Task<ResponseDto<List<MediaDto>>> GetMediaForEventAsync(Guid EventId,CancellationToken ct);
        public Task<ResponseDto<List<MediaDto>>> GetMediaForUserOrUserAgentAsync(Guid AddedById,Guid EventId,CancellationToken ct);
        public Task<ResponseDto<bool?>> ChangeVisability(Guid MediaId,Guid UserId,CancellationToken ct);

    }
}