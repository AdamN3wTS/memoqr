using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IPurchaseDbService
    {
        public Task<Purchase?> CreatePurchase(Guid PackageId,Guid UserId,CancellationToken ct);

    }
}