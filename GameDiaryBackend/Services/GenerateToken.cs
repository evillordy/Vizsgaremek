using GameDiaryBackend.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GameDiaryBackend.Services
{
    public class GenerateToken
    {
        public string Token(Guid Id, string email, ICollection<Role> roles)
        {
            /* A Token a scalárt megnyitva, a Headers mezőt lenyitva,
              accept alatti mezőbe kell írni:
            Authorization
            és a tőle jobbra lévő mezőbe pedig, hogy
            Bearer +ctrlV(Token)            
            */
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("egyedi-azonosito-ami-legalabb-harmincketto-karakteres");
            var claimList = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),

            };
            foreach (var r in roles)
            {
                claimList.Add(new Claim(ClaimTypes.Role, r.Name!));
            }
            var tokenDescription = new SecurityTokenDescriptor
            {
                Audience = "client-api",
                Issuer = "auth-api",
                Subject = new ClaimsIdentity(claimList),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials =new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)

            };
            var token = tokenHandler.CreateToken(tokenDescription);
            return tokenHandler.WriteToken(token);
        }
        
    }
}
