using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IUserAgentDbService
    {
        public Task<UserAgentDto?> GetFullUserAgentAsync(string? Token,CancellationToken ct);
        public Task<UserAgent> CreateUserAgent(string? Name,Guid EventId,CancellationToken ct);

    
    }
}