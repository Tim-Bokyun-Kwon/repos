using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace M3.API.M3P.Auth
{
    /// <summary>
    /// Authentication Helper class that provides helper methods for authentication
    /// </summary>
    public static class EncryptionHelper
    {
        #region private constants
        private const string ENCRYPTION_KEY = "714b4649-84e5-4513-a1d6-35cac3cf3c36";

        #endregion


        #region private static members
        private static readonly byte[] s_Salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };

        #endregion


        #region public static methods
        /// <summary>
        /// Encrypt password
        /// </summary>
        /// <param name="text">password to be encrypted</param>
        /// <returns></returns>
        public static string Encrypt(string text)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(text);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(ENCRYPTION_KEY, s_Salt);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    string passwordEncrypted = Convert.ToBase64String(ms.ToArray());

                    return passwordEncrypted;
                }
            }
        }

        public static string Decrypt(string cipherText)
        {
            try
            {
                using (Aes encryptor = Aes.Create())
                {
                    byte[] encryptedBytes = Convert.FromBase64String(cipherText);
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(ENCRYPTION_KEY, s_Salt);
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);


                    // Create the streams used for encryption.
                    using (MemoryStream msEncrypt = new MemoryStream())
                    {
                        using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            csEncrypt.Write(encryptedBytes, 0, encryptedBytes.Length);
                            csEncrypt.Close();
                        }
                        return Encoding.Unicode.GetString(msEncrypt.ToArray());
                    }
                }
            }
            catch (Exception e)
            {
                return string.Empty;
            }
        }

        #endregion
    }

}
