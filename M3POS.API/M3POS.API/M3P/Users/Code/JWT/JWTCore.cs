using M3.API.M3P.Users;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace M3.API.M3P.JWT
{
    public class JWTCore
    {
        private static string s_issuer;
        private static string s_audience;
        private static string s_securityKey;
        public static string Issuer
        {
            get
            {
                return s_issuer;
            }
        }
        public static string Audience
        {
            get
            {
                return s_audience;
            }
        }

        public static string SecurityKey
        {
            get
            {
                return s_securityKey;
            }
        }

        public static void RegisterAuthInfo(string issuer, string audience)
        {
            s_issuer = issuer;
            s_audience = audience;
        }

        public static void RegisterSecurityKey(string securityKey)
        {
            s_securityKey = securityKey;
        }

        private const int ExpiryMins = 30;

        public static string GenerateJWTToken(UserAuthInfo userInfo)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
                        {
                            new Claim(JwtRegisteredClaimNames.Sub, userInfo.Name),
                            new Claim("role", userInfo.Role),
                            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        };
            var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(ExpiryMins),
            signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
