using BCrypt.Net;
using System.Net.Mail;

namespace Common.HelperFunctions
{
    public static class UserHelperFunc
    {
        public static string HashPassword(string password)
        {
            // Implement a secure hashing mechanism (e.g., BCrypt)
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool IsValidEmailFormat(string email)
        {
            try
            {
                return new MailAddress(email).Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static void ValidateCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required", nameof(password));

            if (!IsValidEmailFormat(email))
                throw new ArgumentException("Invalid email format", nameof(email));
        }
    }
}
