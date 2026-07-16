
using api.Models.Dtos;

namespace api.Services
{
    public interface IUserAgentService 
    {
        public Task<ResponseDto<UserAgentDto?>> GetUserAgentByTokenAsync(string token,Guid EventId,CancellationToken ct);
        
    }
}