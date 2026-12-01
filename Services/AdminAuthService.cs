
using System;
using System.Security.Cryptography;

namespace ReservationSalles.Services;

public static class AdminAuthService
{
    private const string EmailAdmin = "Yanis@admin.com";

    private const string SelBase64 =
        "nhgFC+KKlxEMH4oTnQix5A==";

    private const string EmpreinteBase64 =
        "eLyVJQJYbS/5/WRUuNTQiLf8kcTJUKwAMJexGBpwNZY=";

    private const int Iterations = 600000;

    public static bool VerifierConnexion(
        string email,
        string motDePasse)
    {
        if (!string.Equals(
                email.Trim(),
                EmailAdmin,
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.IsNullOrEmpty(motDePasse))
            return false;

        byte[] sel =
            Convert.FromBase64String(SelBase64);

        byte[] empreinteAttendue =
            Convert.FromBase64String(EmpreinteBase64);

        byte[] empreinteCalculee =
            Rfc2898DeriveBytes.Pbkdf2(
                motDePasse,
                sel,
                Iterations,
                HashAlgorithmName.SHA256,
                32);

        return CryptographicOperations.FixedTimeEquals(
            empreinteCalculee,
            empreinteAttendue);
    }
}
