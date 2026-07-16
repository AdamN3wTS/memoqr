using api.Data;
using api.DbServices;
using api.Helpers;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public class PackageService : IPackageService
    {
        private readonly IPackageDbService _packageDbService;
        public PackageService(IPackageDbService packageDbService)
        {
            _packageDbService=packageDbService;
        }
        public async Task<ResponseDto<List<PackageDto>>> GetPackagesAsync(CancellationToken ct)
        {
            try
            {
                var packages = await _packageDbService.GetPackagesAsync(ct);
                var list = packages.Select(p=>new PackageDto
                (
                    p.Id,
                    Enum.GetName(p.Type),
                    p.Price,
                    p.Limit
                    
                )).ToList();
                return ResponseHelper.GenerateResponse<List<PackageDto>>(list,"success",true,false);
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}