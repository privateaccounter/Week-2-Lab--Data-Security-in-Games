using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class SimpleAes
{
    //I UNDERSTAND THAT THIS IS NOT SOMETHING THAT SHOULD MAKE IT INTO REAL PROJECTS. AN ACTUAL
    //ENCRYPTION THAT A TODDLER DIDN'T DROOL OUT OF THEIR MOUTH WOULD BE USED.
    private static readonly byte[] iv = new byte[16];

    private static byte[] KeyFromPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    public static string Encrypt(string plaintext, string password)
    {
        byte[] key = KeyFromPassword(password);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plaintext);
                    }
                }

                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    public static string Decrypt(string ciphertext, string password)
    {
        byte[] key = KeyFromPassword(password);
        byte[] buffer = Convert.FromBase64String(ciphertext);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (MemoryStream ms = new MemoryStream(buffer))
            {
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }
    }
}
