using System.Security.Cryptography;
using System.Text;

namespace GameDiaryBackend.Services
{
    public class PasswordHasher
    {
        //A titkosítás menete 3 változó random byte tömb alapján történik a tikosítás.
        //A salt a visszafelytési kulcs. 
        public (string Hash, string Salt) HashPassword(string Password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(16);
            var hmac = new HMACSHA256(saltBytes);
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(Password));

            return(Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
        }

        // Ellenőrzéshez használt megoldás, visszafelytés meg igaz hamis összehasonlítás.
        public bool Verify(string Password, string storedHash, string storedSalt)
        {
            var saltBytes = Convert.FromBase64String(storedSalt);
            var hmac = new HMACSHA256(saltBytes);
            var computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Password));
            var storedHashBytes = Convert.FromBase64String(storedHash);
            return CryptographicOperations.FixedTimeEquals(computeHash, storedHashBytes);
        }
    }
}
