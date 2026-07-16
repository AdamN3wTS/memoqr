using System.Security.Cryptography;
using api.Data;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class UserAgentDbService : IUserAgentDbService
    {
        private readonly AppDbContext _dbContext;
        public UserAgentDbService(AppDbContext appDbContext)
        {
            _dbContext=appDbContext;
        }

        public async Task<UserAgent> CreateUserAgent(string? Name,Guid EventId,CancellationToken ct)
        {
            var UserAgent = new UserAgent
            {
                VisitorToken=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).ToLower(),
                Name=Name,
                EventId=EventId,
            };
            await _dbContext.UserAgents.AddAsync(UserAgent,ct);
            await _dbContext.SaveChangesAsync(ct);
            return UserAgent;
        }

        public async Task<UserAgentDto?> GetFullUserAgentAsync(string? Token,CancellationToken ct)
        {
            var UserAgent = await _dbContext.UserAgents.FirstOrDefaultAsync(p=>p.VisitorToken==Token,ct);
            if (UserAgent == null)
            {
                return null;
            }
            var dto = new UserAgentDto
                {
                    VisitorId=UserAgent.Id,
                    VisitorToken=UserAgent.VisitorToken,
                    Medias=new(),
                    Name=UserAgent.Name
                };
            
            return dto;
        }
    
    }
}