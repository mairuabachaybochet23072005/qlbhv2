using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using WindowsFormsApp1.Data.Ef;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public class AuthService
    {
        private readonly SalesDbContext _ctx;
        public AuthService(SalesDbContext ctx)
        {
            _ctx = ctx;
        }

        public User Login(string username, string password)
        {
            var hash = HashPassword(password);
            var user = _ctx.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash && u.Active);
            return user;
        }

        public static string HashPassword(string password)
        {
            if (password == null) return null;
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
            }
        }

        public void EnsureAdminUser()
        {
            if (!_ctx.Users.Any())
            {
                _ctx.Users.Add(new User
                {
                    Username = "admin",
                    FullName = "Administrator",
                    PasswordHash = HashPassword("admin123")
                });
                _ctx.SaveChanges();
            }
        }
    }
}
