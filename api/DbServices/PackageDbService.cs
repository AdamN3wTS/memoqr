using api.Data;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class PackageDbService : IPackageDbService
    {
        private readonly AppDbContext _dbContext;
        public PackageDbService(AppDbContext appDbContext)
        {
            _dbContext=appDbContext;
        }
        public async Task<Package?> FindPackageById(Guid PackageId,CancellationToken ct)
        {
            try
            {
                var Package = await _dbContext.Packages.Where(p=>p.Id==PackageId).FirstOrDefaultAsync(ct);
                return Package;
            }
            catch(Exception ex)
            {
                throw new Exception();
            }
        }
        public async Task<object?> AddPackageAsync(string Name,decimal Price,PackageEnum Type,int Limit,CancellationToken ct)
        {
            try{
                var Package = new Package
                {
                    Name=Name,
                    Price=Price,
                    Type = Type,
                    Limit = Limit
                };
                await _dbContext.Packages.AddAsync(Package,ct);
                await _dbContext.SaveChangesAsync(ct);
                return null;
            }
            catch(Exception ex)
            {
                throw new Exception($"Błąd tutaj {ex.Message}");
            }
        }
        public async Task<List<Package>> GetPackagesAsync(CancellationToken ct)
        {
            var Packages = await _dbContext.Packages.ToListAsync(ct);
            return Packages;
        }
    }
}