using System.Security.Claims;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IAuthService
    {
        public Task<ResponseDto<LoginResponseDto?>> LoginAsync(LoginDto dto, CancellationToken ct);
        public Task<ResponseDto<bool?>> RegisterAsync(RegisterDto dto, CancellationToken ct);
        public Task<ResponseDto<object?>> Logout(string Plain, CancellationToken ct);
        public Task<ResponseDto<LoginResponseDto?>> RefreshTokenAsync(string Plain,CancellationToken ct);
        public Task<ResponseDto<LoginResponseDto?>> FindOrCreateUserGoogleAndGenerateJwt(ClaimsPrincipal User,CancellationToken ct);


    }
}