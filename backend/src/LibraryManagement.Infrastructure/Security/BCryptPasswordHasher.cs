using LibraryManagement.Application.Common.Interfaces;

namespace LibraryManagement.Infrastructure.Security;

public class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(
            password,
            workFactor: WorkFactor);
    }

    public bool Verify(
        string password,
        string passwordHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(
                password,
                passwordHash);
        }
        catch
        {
            return false;
        }
    }
}