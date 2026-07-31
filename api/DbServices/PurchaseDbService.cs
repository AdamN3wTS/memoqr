using api.Data;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public class PurchaseDbService : IPurchaseDbService
    {
        private readonly AppDbContext _dbContext;
        private readonly IPackageDbService _packageDbService;
        public PurchaseDbService(AppDbContext appDbContext,IPackageDbService packageDbService)
        {
            _dbContext=appDbContext;
            _packageDbService= packageDbService;
        }
        public async Task<Purchase?> CreatePurchase(Guid PackageId,Guid UserId,CancellationToken ct)
        {
            try
            {
                var Package = await _packageDbService.FindPackageById(PackageId,ct);
                if (Package == null)
                {
                    return null;
                }
                var purchase = new Purchase
                {
                    PackageId=PackageId,
                    Status = PurchaseStatusEnum.Proccessing,
                    Price=Package.Price,
                    UserId=UserId
                    
                };
                await _dbContext.Purchases.AddAsync(purchase,ct);
                purchase.Status=PurchaseStatusEnum.Success;
                await _dbContext.SaveChangesAsync(ct);
                return purchase;
            }
            catch(Exception ex)
            {
                throw new Exception("Błąd tutaj");
            }
        }
        
    }
}