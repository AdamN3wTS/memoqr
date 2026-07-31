using api.Data;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class MediaDbService:IMediaDbService
    {
        
        private readonly AppDbContext _dbContext;
        public MediaDbService(AppDbContext dbContext)
        {
            _dbContext=dbContext;
        }
        public async Task<bool> InsertNewMedia(Guid MediaId,Guid PartyEventId,string FileUrl,Guid AddedBy)
        {
            var newMedia = new Media
            {
                Id=MediaId,
                AddedBy=AddedBy,
                FileUrl=FileUrl,
                Status=MediaStatus.Added,
                PartyEventId=PartyEventId
            };
            await _dbContext.Medias.AddAsync(newMedia);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<List<Media>> GetMediaByEventIdAsync(Guid EventId,CancellationToken ct)
        {
            try
            {
                var Medias = await _dbContext.Medias.Where(p=>p.PartyEventId==EventId).ToListAsync(ct);
                return Medias;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public async Task<List<Media>> GetMediaByAddedIdAsync(Guid AddedById,Guid EventId,CancellationToken ct)
        {
            try
            {
                var Medias = await _dbContext.Medias.Where(p=>p.AddedBy==AddedById && p.PartyEventId==EventId).ToListAsync(ct);
                return Medias;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public async Task<Media> GetMediaByIdAsync(Guid MediaId,CancellationToken ct)
        {
            try
            {
                var Media = await _dbContext.Medias.Where(p=>p.Id==MediaId).FirstOrDefaultAsync(ct);
                return Media;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public async Task<Media?> EditVisibility(Guid MediaId,CancellationToken ct)
        {
            try
            {
                var Media = await _dbContext.Medias.Where(p=>p.Id==MediaId).FirstOrDefaultAsync(ct);
                if (Media != null)
                {
                    Media.IsVisible=!Media.IsVisible;
                    await _dbContext.SaveChangesAsync(ct);
                }
                return Media;
            }
            catch(Exception ex)
            {
                throw;
            }
        } 

    }
}