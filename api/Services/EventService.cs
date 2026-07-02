using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.Services
{
    public class EventService : IEventService
    {
       
        private readonly IEventDbService _eventDbService;
        private readonly ILogger<EventService> _logger;
        public EventService(IEventDbService eventDbService, ILogger<EventService> logger)
        {
            _logger = logger;
            _eventDbService=eventDbService;
        }
        public async Task<ResponseDto<Guid?>> CreateEventAsync(Guid UserId,CreateEventDto dto,CancellationToken ct)
        {
            try
            {
            
                _logger.LogError($"User : {UserId} started creating Event with Package : {dto.PackageId}");
                var Event= await _eventDbService.CreateEventWithPurchaseAsync(UserId,dto.Name,dto.PackageId,(EventEnum)dto.type,ct);
                if (Event == null)
                {
                    _logger.LogError($"CreateEventWithPurchaseAsync Error: {Event.Message}");
                    return ResponseHelper.GenerateResponse<Guid?>(Guid.Empty,"failed",false);
                }
                return ResponseHelper.GenerateResponse<Guid?>(Event.Data.Id,"success",true);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<Guid?>(Guid.Empty,"failed",false);

                ;
            }
                
        }
    }
}