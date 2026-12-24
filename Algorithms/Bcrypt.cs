using System;
using System.Text;
using BC = BCrypt.Net.BCrypt;

public static class Bcrypt
{
    public static string Generate(string password)
    {
        if (Encoding.UTF8.GetByteCount(password) > 72)
            throw new ArgumentException("Password exceeds 72 UTF-8 bytes.");

        return BC.HashPassword(password, 10);
    }

    public static bool Verify(string password, string hash)
    {
        if (Encoding.UTF8.GetByteCount(password) > 72)
            throw new ArgumentException("Password exceeds 72 UTF-8 bytes.");

        return BC.Verify(password, hash);
    }
}
