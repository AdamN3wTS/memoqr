using api.Data;
using api.Models;
using api.Models.Dtos;

namespace api.Services
{
    public class MediaService : IMediaService
    {
        private readonly AppDbContext _dbContext;
        public MediaService(AppDbContext appDbContext)
        {
            _dbContext=appDbContext;
        }
        public async Task<ResponseDto<bool?>> UploadDoneFile(UploadDone dto)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto<UploadFile?>> UploadFile()
        {
            throw new NotImplementedException();
        }
    }
}