using api.Data;
using api.Helpers;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Cloudflare.NET.Security.Rulesets.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class EventDbService : IEventDbService
    {
        private readonly AppDbContext _dbContext;
        private readonly IPackageDbService _packageDbService;
        public EventDbService(AppDbContext appDbContext,IPackageDbService packageDbService)
        {
            _dbContext=appDbContext;
            _packageDbService = packageDbService;
        }
        public async Task<ResponseDto<PartyEvent?>> CreateEventWithPurchaseAsync(Guid EventId,Guid UserId,string QrUrl,string Name,Guid PackageId,EventEnum Type,CancellationToken ct)
        {
            try
            {
                var Package = await  _packageDbService.FindPackageById(PackageId,ct);
                if (Package == null)
                {
                    throw new ArgumentNullException();
                }
                var Event = new PartyEvent
                {
                    Id=EventId,
                    QrUrl=QrUrl,
                    UserId=UserId,
                    PackageId=PackageId,
                    Name=Name,
                    Type=Type,
                    Status =EventStatusEnum.Proccessing,
                    Limit=Package.Limit,
                    MaxDays=Package.MaxDays,
                    MaxViewDays=Package.MaxViewDays,
                    IsVideoAccepted=Package.IsVideoAccepted,
                    EndAt = DateTime.UtcNow.AddDays(Package.EndAtDays)
                };
                await _dbContext.PartyEvents.AddAsync(Event,ct);
                var purchase = new Purchase
                {
                    UserId = UserId,
                    PackageId = PackageId,
                    PartyEventId = Event.Id, 
                    Price = Package.Price,
                    Status = PurchaseStatusEnum.Success 
                };
                await _dbContext.Purchases.AddAsync(purchase,ct);

                Event.Status=EventStatusEnum.Success;
                await _dbContext.SaveChangesAsync(ct);
                return ResponseHelper.GenerateResponse<PartyEvent?>(Event,"Success",true);
            }
            catch(Exception ex)
            {
                return ResponseHelper.GenerateResponse<PartyEvent?>(null,ex.Message,false);
            }
        }
        public async Task<List<PartyEvent?>?> FindEventsForUserAsync(Guid UserId,CancellationToken ct)
        {
            var Events = await _dbContext.PartyEvents.Where(p=>p.UserId==UserId).ToListAsync(ct);
            
            return Events;
        }
        public async Task<PartyEvent?> FindPartyEventByIdAsync(Guid EventId,CancellationToken ct)
        {
            try
            {
                var Event = await _dbContext.PartyEvents.Where(p=>p.Id==EventId).FirstOrDefaultAsync(ct);
                return Event;
            }
            catch(Exception ex)
            {
                throw new Exception();
                
            }
        }

        public async Task<bool> IsUserOwnerEvent(Guid EventId, Guid UserId, CancellationToken ct)
        {
            try
            {
                var eventFromDb = await _dbContext.PartyEvents.FirstOrDefaultAsync(p=>p.UserId==UserId && p.Id==EventId,ct);
                return eventFromDb!=null;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> SetPasswordForEvent(Guid EventId, string? password, CancellationToken ct)
        {
            var Event = await _dbContext.PartyEvents.FirstOrDefaultAsync(p=>p.Id==EventId,ct);
            if (Event == null)
            {
                return false;
            }
            Event.IsPassword=true;
            if(password!=null && !string.IsNullOrWhiteSpace(password))
            {
                var passwrodHash = PasswordHelper.PasswordHash(password);
                Event.Password=passwrodHash;
            }
            else
            {
                Event.Password=null;
            }
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<PartyEvent?> UpdateStatus(Guid EventId,EventStatusEnum status,CancellationToken ct)
        {
            try
            {
                var Event = await FindPartyEventByIdAsync(EventId,ct);
                if (Event == null)
                {
                    return null;
                }
                Event.Status=status;
                await _dbContext.SaveChangesAsync(ct);
                return Event;
            }
            catch(Exception ex)
            {
                throw new Exception();
            }
        }
        public async Task<ResponseDto<object?>> CheckIfCanUploadMedia(Guid EventId,bool IsPhoto,CancellationToken ct)
        {
            try
            {
                var Event = await FindPartyEventByIdAsync(EventId,ct);
                if (Event == null)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"Nie znaleziono imprezy.",false);
                }
                if(Event.StoppedAt!=null && Event.StoppedAt < DateTime.UtcNow)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"Nie można już dodawać zdjęć.",false);
                }

                if (Event.MediasLength >= Event.Limit)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"Osiągnięto limit zdjęć.",false);
                }
                if (!Event.IsVideoAccepted && !IsPhoto)
                {
                    return ResponseHelper.GenerateResponse<object?>(null,"Nie możesz dodawać filmów.",false);
                }
                Event.MediasLength++;
                if(Event.StoppedAt==null && Event.MediasLength == 10)
                {
                    Event.StoppedAt=DateTime.UtcNow.AddDays(Event.MaxDays);
                }
                
                await _dbContext.SaveChangesAsync(ct);
                return ResponseHelper.GenerateResponse<object?>(null,"success",true,false);
            }
            catch(Exception ex)
            {
                throw new Exception();
            }
        }

        
    }
}