using api.Data;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IPackageService
    {
        public Task<ResponseDto<List<PackageDto>>> GetPackagesAsync(CancellationToken ct);

    }
}