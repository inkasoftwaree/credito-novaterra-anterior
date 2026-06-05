using System.Security.Cryptography;
using System.Text;

namespace Mozo.Comun.Helper.util;

public class Cripto
{
    public static string Encripta(string sIn, string key)
    {
        return sIn;
        TripleDESCryptoServiceProvider DES = new();
        MD5CryptoServiceProvider hashMD5 = new();
        // Compute the MD5 hash.
        DES.Key = hashMD5.ComputeHash(Encoding.ASCII.GetBytes(key));
        // Set the cipher mode.
        DES.Mode = CipherMode.ECB;
        // Create the encryptor.
        var DESEncrypt = DES.CreateEncryptor();
        // Get a byte array of the string.
        var Buffer = Encoding.ASCII.GetBytes(sIn);
        // Transform and return the string.
        return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
    }

    public static string Decripta(string sOut, string key)
    {
        return sOut;
        TripleDESCryptoServiceProvider DES = new();
        MD5CryptoServiceProvider hashMD5 = new();
        // Compute the MD5 hash.
        DES.Key = hashMD5.ComputeHash(Encoding.ASCII.GetBytes(key));
        // Set the cipher mode.
        DES.Mode = CipherMode.ECB;
        // Create the decryptor.
        var DESDecrypt = DES.CreateDecryptor();
        var Buffer = Convert.FromBase64String(sOut);
        // Transform and return the string.
        return Encoding.ASCII.GetString(DESDecrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
    }
}