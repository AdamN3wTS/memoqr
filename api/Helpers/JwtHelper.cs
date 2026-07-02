using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using api.Models;
using System.Text;
using System;
using System.Reflection.Metadata;
using System.Text.Unicode;
using System.Numerics;
using api.Models.Enums;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.WebUtilities;
using System.Runtime.Intrinsics.Arm;
namespace api.Helpers
{
    public static class JwetHelper
    {
        
        public static string GenerateAccessToken(User User){
            var Key = Environment.GetEnvironmentVariable("JWT_KEY");
            var Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
            var Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
            var AccessMinute = int.TryParse(Environment.GetEnvironmentVariable("JWT_AM"), out var m) ? m : 30;
            var Exp = DateTime.UtcNow.AddMinutes(AccessMinute);
            var IssuedAt = ((long)(DateTime.UtcNow-DateTime.UnixEpoch).TotalSeconds).ToString();
            var Claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub,User.Id.ToString()),
                new(JwtRegisteredClaimNames.Email,User.Email.ToString()),
                new(JwtRegisteredClaimNames.Name,User.Name.ToString()),
                new(ClaimTypes.Role,Enum.GetName<RoleEnum>(User.Role)),
                new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Iat,IssuedAt,ClaimValueTypes.Integer64),
            };
            var SigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var Creds = new SigningCredentials(SigningKey,SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer:Issuer,
                audience:Audience,
                claims: Claims,
                notBefore:DateTime.UtcNow,
                expires: Exp,
                signingCredentials: Creds
            );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
        public static(string Plain,string Hash,DateTime Exp) GenerateRefreshToken()
        {
            var Days = int.TryParse(Environment.GetEnvironmentVariable("JWT_AD"),out var m) ? m : 45;
            var bytes = RandomNumberGenerator.GetBytes(32);
            var plain = WebEncoders.Base64UrlEncode(bytes);
            var hashBytes = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(plain)));
            var ExpDate = DateTime.UtcNow.AddDays(Days);
            return(plain,hashBytes,ExpDate);

        }
        public static string HashRefreshToken(string Plain)
        {
            var hashBytes = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(Plain)));
            return hashBytes;
        }
    }
}