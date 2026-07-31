using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IMediaDbService
    {
        
        public  Task<bool> InsertNewMedia(Guid MediaId,Guid PartyEventId,string FileUrl,Guid AddedBy);
        public Task<List<Media>> GetMediaByEventIdAsync(Guid EventId,CancellationToken ct);
        public Task<Media> GetMediaByIdAsync(Guid MediaId,CancellationToken ct);

        public Task<List<Media>> GetMediaByAddedIdAsync(Guid AddedById,Guid EventId,CancellationToken ct);
        public  Task<Media?> EditVisibility(Guid MediaId,CancellationToken ct);


    }
}