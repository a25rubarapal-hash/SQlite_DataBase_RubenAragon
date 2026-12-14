using System;
using System.Security.Cryptography;

public static class PasswordHash
{
    public static string Crear(string password)
    {
        byte[] salt = new byte[16];

        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
        {
            random.GetBytes(salt);
        }

        return Convert.ToBase64String(salt) + ":" + Calcular(password, salt);
    }

    public static bool Comprobar(string password, string guardado)
    {
        string[] partes = guardado.Split(':');

        if (partes.Length != 2)
            return false;

        byte[] salt = Convert.FromBase64String(partes[0]);

        return Calcular(password, salt) == partes[1];
    }

    private static string Calcular(string password, byte[] salt)
    {
        using (Rfc2898DeriveBytes hash = new Rfc2898DeriveBytes(
            password, salt, 600000, HashAlgorithmName.SHA256))
        {
            return Convert.ToBase64String(hash.GetBytes(32));
        }
    }
}