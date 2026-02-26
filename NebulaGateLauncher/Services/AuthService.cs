using System.IO;
using NebulaGateLauncher.Models;

namespace NebulaGateLauncher.Services
{
    public static class AuthService
    {
        private static readonly string usersPath =
            Path.Combine("Data", "users.txt");

        public static User Authenticate(string login, string password)
        {
            if (!File.Exists(usersPath))
                return null;

            var lines = File.ReadAllLines(usersPath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(';');
                if (parts.Length < 3)
                    continue;

                if (parts[0] == login && parts[1] == password)
                {
                    return new User
                    {
                        Login = parts[0],
                        Password = parts[1],
                        Role = parts[2]
                    };
                }
            }

            return null;
        }
    }
}
