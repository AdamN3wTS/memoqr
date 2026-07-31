using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public class UserAgentService : IUserAgentService
    {
        private readonly IUserAgentDbService _userAgentDbService;
        private readonly  IMediaService _mediaService;
        private readonly ILogger<UserAgentService> _logger;
        public UserAgentService(IUserAgentDbService userAgentDbService,IMediaService mediaService,ILogger<UserAgentService> logger)
        {
            _mediaService=mediaService;
            _logger=logger;
            _userAgentDbService=userAgentDbService;
        }
        public async Task<ResponseDto<string?>> CreateUserAgentAsync(string? Name,CancellationToken ct)
        {
             try
            {
                var UserAgent = await _userAgentDbService.CreateUserAgent(Name,ct);
                if (UserAgent == null)
                {
                    return ResponseHelper.GenerateResponse<string?>(null,"failed",false);
                }
                
                return ResponseHelper.GenerateResponse<string?>(UserAgent.VisitorToken,"success",true);

            }
            catch(Exception ex)
            {
                return ResponseHelper.GenerateResponse<string?>(null,"error",false,true);
            }
        }
        public async Task<ResponseDto<UserAgentDto?>> GetUserAgentByTokenAsync(string token,Guid EventId,CancellationToken ct)
        {
            try
            {
                
                _logger.LogInformation("elo szukamy cie gosciu");
                var UserDto = await _userAgentDbService.GetFullUserAgentAsync(token,ct);
                if (UserDto == null)
                {
                    _logger.LogInformation("nie ma cie");

                    return ResponseHelper.GenerateResponse<UserAgentDto?>(null,"failed",false);
                }
                var Medias =  await _mediaService.GetMediaForUserOrUserAgentAsync(UserDto.VisitorId,EventId,ct);
                UserDto.Medias=Medias.Data ?? new();
                return ResponseHelper.GenerateResponse<UserAgentDto?>(UserDto,"success",true);

            }
            catch(Exception ex)
            {
                throw;
                return ResponseHelper.GenerateResponse<UserAgentDto?>(null,"error",false,true);
            }
        }

        
    }
}