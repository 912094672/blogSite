using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BlogSite.WxApi.WxServices
{
    public class JwtService:IJwtService
    {
        public static RSA ReadWriteRsa()
        {
            var rsa =RSA.Create();
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream("BlogSite.WxApi.Certs.full.pem"))
            {
                using (var fr = new StreamReader(stream))
                {
                    string content = fr.ReadToEnd();
                    rsa.ImportFromPem(content);
                }

            }
            return rsa;
        }

        public static RSA ReadOnlyRsa()
        {
            var rsa = RSA.Create();
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream("BlogSite.WxApi.Certs.public.pem"))
            {
                using (var fr = new StreamReader(stream))
                {
                    string content = fr.ReadToEnd();
                    rsa.ImportFromPem(content);
                }

            }
            return rsa;
        }

        RSA rsa;

        public JwtService(RSA rsa) {
            
            this.rsa = rsa;
        
        }

        public string CreateJwtByUsername(string username)
        {
            var para = rsa.ExportParameters(true);
            
            Claim nameClaim = new Claim("username",username);
           
            var credentials = new SigningCredentials(new RsaSecurityKey(para), SecurityAlgorithms.RsaSha256);

            var token = new JwtSecurityToken("self",
              "self",
              new[] { nameClaim },
              expires: DateTime.Now.AddMinutes(120),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GetUserNameByJwt(string Jwt)
        {
            var para = GetValidationParameters();
            var claims = new JwtSecurityTokenHandler().ValidateToken(Jwt, para, out var rawToken);
            return claims.Claims.First(c => c.Type == "username").Value;
        }

        public TokenValidationParameters GetValidationParameters()
        {
            var key = new RsaSecurityKey(rsa.ExportParameters(false));
            return new TokenValidationParameters
            {
                ClockSkew = TimeSpan.FromMinutes(5),
                IssuerSigningKeys = new[] { key},
                RequireSignedTokens = true,
                RequireExpirationTime = true,
                ValidateLifetime = true,
                ValidateAudience = false,
                ValidAudience = "api://default",
                ValidateIssuer = false,
            };
        }
    }
}
