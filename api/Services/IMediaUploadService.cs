using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IMediaUploadService
    {
        public string GenerateUploadUrl(Guid EventId,Guid MediaId,long ContentLength,string ContentType);
        public Task<string?> InsertCodeQr(byte[] qr,Guid EventId);
    }
}