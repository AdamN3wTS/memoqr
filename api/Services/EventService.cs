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
        private readonly IMediaService _mediaService;
        private readonly IMediaUploadService _mediaUploadService;
        private readonly ILogger<EventService> _logger;
        public EventService(IEventDbService eventDbService, ILogger<EventService> logger,IMediaService mediaService,IMediaUploadService mediaUploadService)
        {
            _logger = logger;
            _mediaService = mediaService;
            _eventDbService=eventDbService;
            _mediaUploadService = mediaUploadService;
        }
        public async Task<ResponseDto<object?>> IsUserOwnerEventAsync(Guid UserId,Guid EventId,CancellationToken ct)
        {
            try
            {
            
               
                var Event= await _eventDbService.IsUserOwnerEvent(EventId,UserId,ct);
                if (Event == null)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"failed",false);
                }
                return ResponseHelper.GenerateResponse<object?>(null,"success",true);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<object?>(null,"error",false,true);

                
            }
        }
        public async Task<ResponseDto<Guid?>> CreateEventAsync(Guid UserId,CreateEventDto dto,CancellationToken ct)
        {
            try
            {
            
                _logger.LogError($"User : {UserId} started creating Event with Package : {dto.PackageId}");
                var EventId= Guid.NewGuid();
                var QrCode = QrHelper.GenerateEventQr(EventId);
                var Url = await _mediaUploadService.InsertCodeQr(QrCode,EventId);
                var Event= await _eventDbService.CreateEventWithPurchaseAsync(EventId,UserId,Url,dto.Name,dto.PackageId,(EventEnum)dto.Type,ct);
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
                return ResponseHelper.GenerateResponse<Guid?>(Guid.Empty,"failed",false,true);

                
            }
                
        }
        public async Task<ResponseDto<List<EventDto>?>> GetEventsForUser(Guid UserId,CancellationToken ct)
        {
            try
            {
                var Events = await _eventDbService.FindEventsForUserAsync(UserId,ct);
                if (Events == null)
                {
                    return ResponseHelper.GenerateResponse<List<EventDto>?>(new List<EventDto>(),"failed",false,false);
                }
                var EventsDto = Events.Select(p=>new EventDto(p.Id,p.Name,p.QrUrl,p.PackageId,p.Type,p.Status,p.EndAt,p.StoppedAt)).ToList();
                return ResponseHelper.GenerateResponse<List<EventDto>?>(EventsDto,"success",true,false);

            }
            catch(Exception ex)
            {

                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<List<EventDto>?>(new List<EventDto>(),"failed",false,true);
            }
        }
        public async Task<ResponseDto<EventDto?>> GetEventByIdAsync(Guid EventId,CancellationToken ct)
        {
            try
            {
                var Event = await _eventDbService.FindPartyEventByIdAsync(EventId,ct);
                if (Event == null)
                {
                    return ResponseHelper.GenerateResponse<EventDto?>(null,"failed",false,false);
                }
                var EventDto = new EventDto(Event.Id,Event.Name,Event.QrUrl,Event.PackageId,Event.Type,Event.Status,Event.EndAt,Event.StoppedAt);
                return ResponseHelper.GenerateResponse<EventDto>(EventDto,"success",true,false);

            }
            catch(Exception ex)
            {

                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<EventDto?>(null,"failed",false,true);
            }
        }

        public async Task<ResponseDto<FullEventDto?>> GetFullEventByIdAsync(Guid EventId, Guid UserId, CancellationToken ct)
        {
            try
            {
                var isUserOwner = await _eventDbService.IsUserOwnerEvent(EventId,UserId,ct);
                if (!isUserOwner)
                {
                    return ResponseHelper.GenerateResponse<FullEventDto?>(null,"failed user is not Owner Of This Event",false,false);
                }
                var Event = await _eventDbService.FindPartyEventByIdAsync(EventId,ct);
                if (Event == null)
                {
                    return ResponseHelper.GenerateResponse<FullEventDto?>(null,"failed",false,false);
                }
                var Medias = await _mediaService.GetMediaForEventAsync(EventId,ct);
                var dto = new FullEventDto(Event.Id,Event.Name,Event.QrUrl,Event.PackageId,Event.Type,Event.Status,Event.EndAt,Event.StoppedAt,Event.IsPassword,Medias.Data,Event.Limit,Event.MediasLength);
                return ResponseHelper.GenerateResponse<FullEventDto?>(dto,"success",true,false);
            }
            catch(Exception ex)
            {

                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<FullEventDto?>(null,"failed",false,true);
            }
        }
        public async Task<ResponseDto<FullEventDto?>> GetFullEventGuestByIdAsync(Guid EventId, CancellationToken ct)
        {
            try
            {
                
                var Event = await _eventDbService.FindPartyEventByIdAsync(EventId,ct);
                if (Event == null)
                {
                    return ResponseHelper.GenerateResponse<FullEventDto?>(null,"failed",false,false);
                }
                var Medias = await _mediaService.GetMediaForEventAsync(EventId,ct);
                var dto = new FullEventDto(Event.Id,Event.Name,Event.QrUrl,Event.PackageId,Event.Type,Event.Status,Event.EndAt,Event.StoppedAt,Event.IsPassword,Medias.Data,Event.Limit,Event.MediasLength);
                return ResponseHelper.GenerateResponse<FullEventDto?>(dto,"success",true,false);
            }
            catch(Exception ex)
            {

                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<FullEventDto?>(null,"failed",false,true);
            }
        }

        public async Task<ResponseDto<object?>> SetPasswordForEventAsync(Guid EventId, Guid UserId, string? password, CancellationToken ct)
        {
            try
            {
                var isUserOwner = await IsUserOwnerEventAsync(UserId,EventId,ct);
                if (!isUserOwner.Success)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"failed user is not OwnerOfThisEvent",false,false);
                }
                var SetPassword = await _eventDbService.SetPasswordForEvent(EventId,password,ct);
                if (!SetPassword)
                {
                return ResponseHelper.GenerateResponse<object?>(null,"failed",true,false);
                    
                }
                return ResponseHelper.GenerateResponse<object?>(null,"success",true,false);
            }
            catch(Exception ex)
            {

                _logger.LogError(ex.Message);
                return ResponseHelper.GenerateResponse<object?>(null,"failed",false,true);
            }
        }
        public async Task<ResponseDto<object?>> CheckIfCanUploadMedia(Guid EventId,bool IsPhoto,CancellationToken ct)
        {
            try
            {
                var response = await _eventDbService.CheckIfCanUploadMedia(EventId,IsPhoto,ct);
                return response;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseDto<object?>> CheckPasswordAsync(Guid EventId,string password,CancellationToken ct)
        {
            try
            {
                var response = await _eventDbService.FindPartyEventByIdAsync(EventId,ct);
               
                var checkPassword = PasswordHelper.PasswordVerify(password,response.Password);
                if (!checkPassword)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"failed",false);
                }
                
                return ResponseHelper.GenerateResponse<object?>(null,"success",true);
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }   
}