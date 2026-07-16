using api.Data;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IUserService
    {
        public Task<ResponseDto<UserMeDto?>> GetUserMeAsync(Guid UserId,CancellationToken ct);
    }
}