using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IPackageDbService
    {
        public Task<Package?> FindPackageById(Guid PackageId,CancellationToken ct);
        public Task<object?> AddPackageAsync(string Name,decimal Price,PackageEnum Type,int Limit,CancellationToken ct);
        public Task<List<Package>> GetPackagesAsync(CancellationToken ct);

    }
}