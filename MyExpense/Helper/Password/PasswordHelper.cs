using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyExpense.Helper.Password
{
    public static class PasswordHelper
    {
        private static PasswordHasher hasher = new PasswordHasher();

        // Hash a plain password
        public static string HashPassword(string password)
        {
            return hasher.HashPassword(password);
        }

        // Verify plain password with hash
        public static bool VerifyPassword(string hashedPassword, string plainPassword)
        {
            var result = hasher.VerifyHashedPassword(hashedPassword, plainPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}