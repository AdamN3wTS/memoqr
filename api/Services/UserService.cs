using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserDbService _userDbService;
        private readonly IEventDbService _eventDbService;
        public UserService(IUserDbService userDbService,IEventDbService eventDbService)
        {
            _eventDbService=eventDbService;
            _userDbService=userDbService;
        }
        public async Task<ResponseDto<UserMeDto?>> GetUserMeAsync(Guid UserId,CancellationToken ct)
        {
            if (UserId==null || UserId==Guid.Empty)
            {
                return ResponseHelper.GenerateResponse<UserMeDto?>(null,"failed",false,false);
            }
            var User = await _userDbService.FindUserByIdAsync(UserId,ct);
            if (User == null)
            {
                return ResponseHelper.GenerateResponse<UserMeDto?>(null,"failed",false,false);
                
            }
            var EventsIds = new List<Guid>();
            var Events = await _eventDbService.FindEventsForUserAsync(UserId,ct);
            if (Events != null)
            {
                EventsIds.AddRange(Events.Select(p=>p.Id).ToList());
            }
            var UserMe = new UserMeDto(User.Id,User.Name,User.AvatarURL,User.Email,EventsIds);
            return ResponseHelper.GenerateResponse<UserMeDto?>(UserMe,"success",true,false);

        }
        
    }
}