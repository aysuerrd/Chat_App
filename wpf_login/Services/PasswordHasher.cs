using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Windows.Themes;

namespace wpf_login.Services
{
    public class PasswordHasher: IPasswordHasher
    {
        private readonly IPasswordHasher<object> hasher =  new PasswordHasher<object>();

        public string HashPassword(string password)
        {
            return hasher.HashPassword(null, password);
        }
        public bool VerifyPassword(string password, string hashedPassword)
        {
            var result = hasher.VerifyHashedPassword(null, hashedPassword, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
