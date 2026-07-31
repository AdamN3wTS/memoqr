using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IMediaUploadService
    {
        public Task<ResponseDto<string?>> GenerateUploadUrl(Guid EventId,Guid MediaId,long ContentLength,string ContentType);
        public Task<string?> InsertCodeQr(byte[] qr,Guid EventId);
    }
}