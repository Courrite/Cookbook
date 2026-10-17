using System.Security.Cryptography;

namespace Cookbook.Util;

public static class Cryptography
{
    private const int _hashSize = 32;
    private const int _saltSize = 8;
    private const int _iterations = 600_000;
    private static readonly HashAlgorithmName _hashAlgo = HashAlgorithmName.SHA256;

    public static bool ValidatePassword(string definedPass, string passString, string salt)
    {
        string newPass = GetPasswordHash(passString, salt);
        
        byte[] definedBytes = Convert.FromHexString(definedPass);
        byte[] newBytes = Convert.FromHexString(newPass);

        return CryptographicOperations.FixedTimeEquals(definedBytes, newBytes);
    }

    public static string GetPasswordHash(string word, string salt)
    {
        byte[] saltBytes = Convert.FromHexString(salt);
        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(word, saltBytes, _iterations, _hashAlgo, _hashSize);
        
        return Convert.ToHexString(hashBytes);
    } 

    public static string GenerateSalt()
    {
        return RandomNumberGenerator.GetHexString(_saltSize);
    }
}
