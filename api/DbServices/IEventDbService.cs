using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IEventDbService
    {
        public  Task<List<PartyEvent?>?> FindEventsForUserAsync(Guid UserId,CancellationToken ct);
        public Task<PartyEvent?> UpdateStatus(Guid EventId,EventStatusEnum status,CancellationToken ct);
        public Task<PartyEvent?> FindPartyEventByIdAsync(Guid EventId,CancellationToken ct);
        public Task<ResponseDto<PartyEvent?>> CreateEventWithPurchaseAsync(Guid EventId,Guid UserId,string QrUrl,string Name,Guid PackageId,EventEnum Type,CancellationToken ct);
        public Task<bool> IsUserOwnerEvent(Guid EventId,Guid UserId,CancellationToken ct);
        public Task<bool>  SetPasswordForEvent(Guid EventId,string? password,CancellationToken ct);
    
        public Task<ResponseDto<object?>> CheckIfCanUploadMedia(Guid EventId,bool IsPhoto,CancellationToken ct);

    }

}