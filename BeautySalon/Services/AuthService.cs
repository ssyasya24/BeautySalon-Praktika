using BeautySalon.Data;
using BeautySalon.Models;
using System.Security.Cryptography;

namespace BeautySalon.Services;

public class AuthService
{
    private readonly AppDbContext db;

    public AuthService(AppDbContext db)
    {
        this.db = db;
    }

    public User? Login(string login, string password)
    {
        var user = db.Users.FirstOrDefault(u => u.Login == login);

        if (user == null)
            return null;

        var hasher = new PasswordHasher();

        return hasher.Verify(user.Password, password) ? user : null;
    }
}

public class PasswordHasher
{
    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 600000,
            HashAlgorithmName.SHA256, 32);

        return Convert.ToBase64String(salt) + ":" +
               Convert.ToBase64String(hash);
    }

    public bool Verify(string stored, string password)
    {
        var parts = stored.Split(':');

        if (parts.Length != 2)
            return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);

        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 600000,
            HashAlgorithmName.SHA256, 32);

        return CryptographicOperations.FixedTimeEquals(
            expected, actual);
    }
}