using api.Models;
using api.Models.Dtos;
using api.Models.Enums;

namespace api.DbServices
{
    public interface IUserDbService
    {
        public Task<User?> FindUserByIdAsync(Guid UserId,CancellationToken ct);
        public Task<User?> AddNewUserAsync(string Email,string Name,RoleEnum Role,string? PasswordHash,string? Avatar,string? GoogleId,CancellationToken ct);
        public Task<User?> FindUserByEmailOrNameAsync(string EmailOrName,CancellationToken ct);
    
    }
}