using api.Data;
using api.Helpers;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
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
                    Status =EventStatusEnum.Proccessing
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
        
    }
}