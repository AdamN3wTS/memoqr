using api.DbServices;
using api.Helpers;
using api.Models.Dtos;
using api.Models.Enums;
using api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace api.Controller
{
    [ApiController]
    [Route("api/package")]
    public class PackageController : ControllerBase
    {
        private readonly IPackageDbService _packageDbService;
        private readonly IPackageService _packageService;
        public PackageController(IPackageDbService packageDbService,IPackageService packageService)
        {
            _packageService=packageService;
            _packageDbService=packageDbService;
        }
        public record addPackageDto(string Name,decimal Price,int Type,int Limit);
        [HttpPost("test-add")]
        public async Task<IActionResult> Test(addPackageDto dto,CancellationToken ct)
        {
            var serviceResult = _packageDbService.AddPackageAsync(dto.Name,dto.Price,(PackageEnum)dto.Type,dto.Limit,ct);
            return Ok("Ok");
        }
        [HttpGet("packages")]
        public async Task<IActionResult> GetPackages(CancellationToken ct)
        {
            var serviceResult=await _packageService.GetPackagesAsync(ct);
            return Ok(serviceResult);
        }
        
    }
}