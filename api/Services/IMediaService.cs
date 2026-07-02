using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public interface IMediaService
    {
        public Task<ResponseDto<UploadFile?>> UploadFile();
        public Task<ResponseDto<bool?>> UploadDoneFile(UploadDone dto);
    }
}