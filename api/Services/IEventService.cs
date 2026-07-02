using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IEventService
    {
        public  Task<ResponseDto<Guid?>> CreateEventAsync(Guid UserId,CreateEventDto dto,CancellationToken ct);
    }
}