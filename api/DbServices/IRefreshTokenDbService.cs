using api.Models.Dtos;

namespace api.DbServices
{
    public interface IRefreshTokenDbService
    {
        public Task<NewRefreshTokenResponseDto?> NewRefreshTokenAsync(Guid UserId,CancellationToken ct);
        public  Task<RevokeRefreshTokenDto?> RevokeRefreshTokenAsync (string Hash, CancellationToken ct);
        public  Task<RefreshTokenResponseDto?> RefreshTokenAsync (string Hash, CancellationToken ct);

    }
}
