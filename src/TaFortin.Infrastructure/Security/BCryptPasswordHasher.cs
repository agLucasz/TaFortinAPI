using BCrypt.Net;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Shared.Settings;

namespace TaFortin.Infrastructure.Security
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        private readonly PasswordSettings _passwordSettings;

        public BCryptPasswordHasher(PasswordSettings passwordSettings)
        {
            _passwordSettings = passwordSettings;
        }

        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, _passwordSettings.WorkFactor);
        }

        public bool Verify(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch (SaltParseException)
            {
                return false;
            }
        }
    }
}
