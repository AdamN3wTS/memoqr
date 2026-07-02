using api.Data;
using api.Helpers;
using api.Models;
using api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices
{
    public class RefreshTokenDbService : IRefreshTokenDbService
    {
        private readonly AppDbContext _dbContext;
        public RefreshTokenDbService(AppDbContext appDbContext)
        {
            _dbContext=appDbContext;
        }
        public async Task<RefreshTokenResponseDto?> RefreshTokenAsync (string Hash, CancellationToken ct)
        {
            try
            {
                var OldToken = await _dbContext.RefreshTokens
                    .Where(rt => rt.Hash == Hash
                    && rt.DeletedAt == null
                    && rt.RevokedAt == null
                    && rt.ExpAt > DateTime.UtcNow)
                    .FirstOrDefaultAsync(ct);

                if (OldToken == null)
                {
                    
                    return new RefreshTokenResponseDto("Failed Token was not found",false,null,null,null);;
                }

                
                OldToken.RevokedAt=DateTime.UtcNow;
                OldToken.RevokedReason="replace";
                                
                

                (string Plain, string NewHash, DateTime exp) = JwetHelper.GenerateRefreshToken();


                var newToken = new RefreshToken
                {
                    UserId = OldToken.UserId,
                    Hash = NewHash,
                    ExpAt = exp,
                    ParentId = OldToken?.Id
                };

                await _dbContext.RefreshTokens.AddAsync(newToken, ct);
                await _dbContext.SaveChangesAsync(ct); 

                return new RefreshTokenResponseDto("success",true,OldToken?.UserId,Plain, exp);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new RefreshTokenResponseDto("Failed Error",false,null,null,null);;
            }
        }
        public async Task<RevokeRefreshTokenDto?> RevokeRefreshTokenAsync (string Hash, CancellationToken ct)
        {
            try
            {
                

                var Token = await _dbContext.RefreshTokens
                    .Where(rt => rt.Hash == Hash
                        && rt.DeletedAt == null
                        && rt.RevokedAt == null)
                    .FirstOrDefaultAsync(ct);

                if (Token == null)
                {
                    var revokeDto = new RevokeRefreshTokenDto("Token was Revoked",false);
                    return revokeDto;
                }

                
                Token.RevokedAt=DateTime.UtcNow;
                Token.RevokedReason="Logout";
                                
                await _dbContext.SaveChangesAsync(ct); 

                return new RevokeRefreshTokenDto("Token Revoked",true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
                return new RevokeRefreshTokenDto("Error Exception",false);
            }
        }
        public async Task<NewRefreshTokenResponseDto?> NewRefreshTokenAsync(Guid UserId, CancellationToken ct)
        {
            try
            {
                (string Plain, string Hash, DateTime exp) = JwetHelper.GenerateRefreshToken();

                var oldToken = await _dbContext.RefreshTokens
                    .Where(rt => rt.UserId == UserId
                        && rt.DeletedAt == null
                        && rt.ExpAt > DateTime.UtcNow
                        && rt.RevokedAt == null)
                    .OrderByDescending(p => p.CreatedAt)
                    .FirstOrDefaultAsync(ct);

                if (oldToken != null)
                {
                    oldToken.RevokedAt = DateTime.UtcNow;
                    oldToken.RevokedReason = "Login Again";
                }

                var newToken = new RefreshToken
                {
                    UserId = UserId,
                    Hash = Hash,
                    ExpAt = exp,
                    ParentId = oldToken?.Id
                };

                await _dbContext.RefreshTokens.AddAsync(newToken, ct);
                await _dbContext.SaveChangesAsync(ct); 

                return new NewRefreshTokenResponseDto(Plain, exp);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        
    }
}
