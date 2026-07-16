using System.Security.Claims;
using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Cloudflare.NET.User.Models;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserDbService _userDbService;
        private readonly IRefreshTokenDbService _refreshTokenDbService;
        public AuthService(IUserDbService userDbService,IRefreshTokenDbService refreshTokenDbService)
        {
            _userDbService=userDbService;
            _refreshTokenDbService= refreshTokenDbService;
        }
        public async Task<ResponseDto<LoginResponseDto?>> LoginAsync(LoginDto dto, CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(dto.NameOrEmail) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed login is null or white space.",false);
            }
            var User = await _userDbService.FindUserByEmailOrNameAsync(dto.NameOrEmail,ct);
            if (User == null)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed user not found.",false);
                
            }
            bool VerifyPassowrd = PasswordHelper.PasswordVerify(dto.Password,User.PasswordHash!);
            if (!VerifyPassowrd)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed password do not match.",false);
            }
            var Token = await _refreshTokenDbService.NewRefreshTokenAsync(User.Id,ct);
            if (Token == null)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed with generating Token.",false);
            }
            var AccessToken = JwetHelper.GenerateAccessToken(User);

            var Response = new LoginResponseDto(User.Id,Token.plain,AccessToken,Token.exp);
            return ResponseHelper.GenerateResponse<LoginResponseDto?>(Response,"Success",true);    
        }
        public async Task<ResponseDto<bool?>> RegisterAsync(RegisterDto dto, CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email)|| string.IsNullOrWhiteSpace(dto.Password))
            {
                return ResponseHelper.GenerateResponse<bool?>(null,"Failed.",false);
            }
            var PasswordHash = PasswordHelper.PasswordHash(dto.Password);
            var User = await _userDbService.AddNewUserAsync(dto.Email,dto.Name,RoleEnum.User,PasswordHash,null,null,ct);
            if (User == null)
            {
            return ResponseHelper.GenerateResponse<bool?>(null,"Failed.",false);
                
            }
            return ResponseHelper.GenerateResponse<bool?>(null,"Success",true);
        }
        public async Task<ResponseDto<object?>> Logout(string Plain, CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(Plain))
            {
                return ResponseHelper.GenerateResponse<object?>(null,"Failed.",false);
            }
            var Hash = JwetHelper.HashRefreshToken(Plain);
            var JwtResponse = await _refreshTokenDbService.RevokeRefreshTokenAsync(Hash,ct);
            if (JwtResponse == null)
            {
                return ResponseHelper.GenerateResponse<object?>(null,"Failed.",false);
            }
            return ResponseHelper.GenerateResponse<object?>(null,JwtResponse.message,JwtResponse.success);
        }
        public async Task<ResponseDto<LoginResponseDto?>> RefreshTokenAsync(string Plain,CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(Plain))
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed.",false);
            }
            var Hash = JwetHelper.HashRefreshToken(Plain);
            var JwtResponse = await _refreshTokenDbService.RefreshTokenAsync(Hash,ct);
            if (JwtResponse?.success==false || JwtResponse==null)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed Token was revoked.",false);
            }
            var User = await _userDbService.FindUserByIdAsync(JwtResponse.UserId.Value,ct);
            if (User == null)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"User not found",false);
            }
            var AccessToken = JwetHelper.GenerateAccessToken(User);

            var Response = new LoginResponseDto(User.Id,JwtResponse.plain,AccessToken,JwtResponse.exp.Value);
            return ResponseHelper.GenerateResponse<LoginResponseDto?>(Response,"Success",true);    
        }
        public async Task<ResponseDto<LoginResponseDto?>> FindOrCreateUserGoogleAndGenerateJwt(ClaimsPrincipal UserClaim,CancellationToken ct)       
        {
            
            var googleId= UserClaim.FindFirstValue(ClaimTypes.NameIdentifier);
            var name= UserClaim.FindFirstValue(ClaimTypes.Name);
            var email= UserClaim.FindFirstValue(ClaimTypes.Email);

            Console.WriteLine(email,name,googleId);
            var User = await _userDbService.FindUserByEmailOrNameAsync(email,ct);
            if (User == null)
            {
                var avatarUrl = UserClaim.FindFirstValue("urn:google:picture");
                var UserCreated = await _userDbService.AddNewUserAsync(email,name,RoleEnum.User,null,avatarUrl,googleId,ct);
                if (UserCreated == null)
                {
                    return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"failed",false);
                }
                User=UserCreated;
            }
            
            var Token = await _refreshTokenDbService.NewRefreshTokenAsync(User.Id,ct);
            if (Token == null)
            {
                return ResponseHelper.GenerateResponse<LoginResponseDto?>(null,"Failed with generating Token.",false);
            }
            var AccessToken = JwetHelper.GenerateAccessToken(User);

            var Response = new LoginResponseDto(User.Id,Token.plain,AccessToken,Token.exp);
            return ResponseHelper.GenerateResponse<LoginResponseDto?>(Response,"Success",true);   

        }
    }

}
