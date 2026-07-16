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
        public UserAgentService(IUserAgentDbService userAgentDbService,IMediaService mediaService)
        {
            _mediaService=mediaService;
            _userAgentDbService=userAgentDbService;
        }
        public async Task<ResponseDto<UserAgentDto?>> GetUserAgentByTokenAsync(string token,Guid EventId,CancellationToken ct)
        {
            try
            {
                var UserDto = await _userAgentDbService.GetFullUserAgentAsync(token,ct);
                if (UserDto == null)
                {
                    return ResponseHelper.GenerateResponse<UserAgentDto?>(null,"failed",false);
                }
                var Medias =  await _mediaService.GetMediaForUserOrUserAgentAsync(UserDto.VisitorId,EventId,ct);
                UserDto.Medias=Medias.Data;
                return ResponseHelper.GenerateResponse<UserAgentDto?>(UserDto,"success",true);

            }
            catch(Exception ex)
            {
                return ResponseHelper.GenerateResponse<UserAgentDto?>(null,"error",false,true);
            }
        }

        
    }
}