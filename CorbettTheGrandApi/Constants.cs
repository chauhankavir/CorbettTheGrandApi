using Microsoft.AspNetCore.Identity;

namespace CorbettTheGrandApi
{
    public class Constants
    {
        public string HashPassword(string plainPassword)
        {
            var hasher = new PasswordHasher<object>();
            return hasher.HashPassword(null, plainPassword);
        }
    }
}