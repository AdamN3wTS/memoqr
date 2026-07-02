using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using api.Models;
using api.Models.Dtos;

namespace api.Helpers
{
    public static class UserHelper
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            
            var UserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if(UserId==null || string.IsNullOrWhiteSpace(UserId))
            {
                return Guid.Empty;
            }
            var UserIdGuid = Guid.Parse(UserId);
            return UserIdGuid;
        }
    }
}