using DeliveryApp.Domain.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;

namespace DeliveryApp.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password) =>
            BCryptNet.HashPassword(password, workFactor: 12);

        public bool Verify(string password, string hash) =>
            BCryptNet.Verify(password, hash);
    }
}
