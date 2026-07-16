using api.Data;
using api.Models;
using api.Models.Dtos;
using api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class UserDbService : IUserDbService
    {
        private readonly AppDbContext _dbContext;
        public UserDbService(AppDbContext appDbContext)
        {
            _dbContext=appDbContext;
        }
        public async Task<User?> AddNewUserAsync(string Email,string Name,RoleEnum Role,string? PasswordHash,string? Avatar,string? GoogleId,CancellationToken ct)
        {
            try
            {
                var NewUser = new User
                {
                    Email=Email,
                    Name=Name,
                    Role=Role,
                    PasswordHash=PasswordHash,
                    google_id=GoogleId,
                    AvatarURL=Avatar
                };
                await _dbContext.Users.AddAsync(NewUser,ct);
                await _dbContext.SaveChangesAsync(ct);
                return NewUser;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<User?> FindUserByIdAsync(Guid UserId,CancellationToken ct)
        {
            try
            {
                var User = await _dbContext.Users.FirstOrDefaultAsync(u=>u.Id==UserId,ct);
                return User;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public async Task<User?> FindUserByEmailOrNameAsync(string EmailOrName, CancellationToken ct)
        {
           try
            {
                var User = await _dbContext.Users.FirstOrDefaultAsync(u=>u.Email==EmailOrName || u.Name==EmailOrName,ct);
                return User;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}