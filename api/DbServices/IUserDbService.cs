using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IUserDbService
    {
        public Task<User?> FindUserByIdAsync(Guid UserId,CancellationToken ct);
        public Task<Guid> AddNewUserAsync(string Email,string Name,RoleEnum Role,string PasswordHash,CancellationToken ct);
        public Task<User?> FindUserByEmailOrNameAsync(string EmailOrName,CancellationToken ct);
    
    }
}