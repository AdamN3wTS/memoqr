using DevOne.Security.Cryptography.BCrypt;
using Microsoft.AspNetCore.Identity;

namespace api.Helpers
{
    public static class PasswordHelper
    {
        public static string PasswordHash(string Password)
        {
            return BCryptHelper.HashPassword(password:Password,salt:BCryptHelper.GenerateSalt());
        }
        public static bool PasswordVerify(string Password,string Hash)
        {
            return BCryptHelper.CheckPassword(Password,Hash);
        }
    }
}