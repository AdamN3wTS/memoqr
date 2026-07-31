using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IEventService
    {
        public Task<ResponseDto<Guid?>> CreateEventAsync(Guid UserId,CreateEventDto dto,CancellationToken ct);
        public Task<ResponseDto<List<EventDto>?>> GetEventsForUser(Guid UserId,CancellationToken ct);
        public Task<ResponseDto<EventDto?>> GetEventByIdAsync(Guid EventId,CancellationToken ct);
        public Task<ResponseDto<FullEventDto?>> GetFullEventByIdAsync(Guid EventId,Guid UserId,CancellationToken ct);
        public Task<ResponseDto<object?>> SetPasswordForEventAsync(Guid EventId,Guid UserId,string? password,CancellationToken ct);
        public Task<ResponseDto<object?>> IsUserOwnerEventAsync(Guid UserId,Guid EventId,CancellationToken ct);

        public Task<ResponseDto<object?>> CheckIfCanUploadMedia(Guid EventId,bool IsPhoto,CancellationToken ct);

        public Task<ResponseDto<object?>> CheckPasswordAsync(Guid EventId,string password,CancellationToken ct);
        public Task<ResponseDto<FullEventDto?>> GetFullEventGuestByIdAsync(Guid EventId, CancellationToken ct);

    }
}