using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ReportSummary
{
    public static class EncryptDecrypt
    {
        public static int iterations = 1000;
        private static ReaderWriterLockSlim _readWriteLock = new ReaderWriterLockSlim();
        public static string GetDecryptedPasswordString(string encryptedPassword, string cipherKey) => Decrypt(encryptedPassword, cipherKey);

        public static string GetEncryptedPasswordString(string password, string cipherKey) => Encrypt(password, cipherKey);

        private static string Encrypt(string clearText, string encryptionKey)
        {
            var retVal = string.Empty;
            if (!string.IsNullOrEmpty(clearText))
            {
                var clearBytes = Encoding.Unicode.GetBytes(clearText);
                retVal = Convert.ToBase64String(EncryptOrDeCrypt(clearBytes, encryptionKey, true));
            }
            return retVal;
        }

        private static string Decrypt(string cipherText, string decryptionKey)
        {
            var retVal = string.Empty;
            if (!string.IsNullOrEmpty(decryptionKey))
            {
                var cipherBytes = Convert.FromBase64String(cipherText);
                return Encoding.Unicode.GetString(EncryptOrDeCrypt(cipherBytes, decryptionKey, false));
            }
            return retVal;
        }

        private static byte[] EncryptOrDeCrypt(byte[] data, string cryptKey, bool isEncrypt)
        {
            var pdb = new PasswordDeriveBytes(cryptKey,
                new byte[]
                {
                    0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d,
                    0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
                });
            var ms = new MemoryStream();
            var alg = Aes.Create();
            alg.Key = pdb.GetBytes(32);
            alg.IV = pdb.GetBytes(16);
            var cs = new CryptoStream(ms, isEncrypt ? alg.CreateEncryptor() : alg.CreateDecryptor(),
                CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.Close();
            var encryptedData = ms.ToArray();
            return encryptedData;
        }

        public static string DecryptStringAES(string cipherText)
        {
            var keybytes = Encoding.UTF8.GetBytes("4512631236589784");
            var iv = Encoding.UTF8.GetBytes("4512631236589784");

            var encrypted = Convert.FromBase64String(cipherText);
            var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
            return decriptedFromJavascript;
        }
        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            // Create an RijndaelManaged object
            // with the specified key and IV.
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                try
                {
                    // Create the streams used for decryption.
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {

                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream
                                // and place them in a string.
                                plaintext = srDecrypt.ReadToEnd();

                            }

                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }

        public static string Decryption(string cipherText)
        {
            string password = "Apps4Pro";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                var salt = cipherBytes.Take(16).ToArray();
                var iv = cipherBytes.Skip(16).Take(16).ToArray();
                var encrypted = cipherBytes.Skip(32).ToArray();
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, salt, 100);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.Padding = PaddingMode.PKCS7;
                encryptor.Mode = CipherMode.CBC;
                encryptor.IV = iv;
                using (MemoryStream ms = new MemoryStream(encrypted))
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (var reader = new StreamReader(cs,Encoding.UTF8))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }
        }

        public static string Encryption(string cipherText)
        {
            string password = "Apps4Pro";
            byte[] cipherBytes = Encoding.UTF8.GetBytes(cipherText);
            byte[] array;
            using (Aes encryptor = Aes.Create())
            {
                var salt = cipherBytes.Take(16).ToArray();
                var iv = cipherBytes.Skip(16).Take(16).ToArray();
                var encrypted = cipherBytes.Skip(32).ToArray();
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, salt, 100);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.Padding = PaddingMode.PKCS7;
                encryptor.Mode = CipherMode.CBC;
                encryptor.IV = iv;
                using (MemoryStream ms = new MemoryStream(encrypted))
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        using (var writter = new StreamWriter(cs))
                        {
                            writter.Write(cipherText);
                        }
                        array = ms.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(array);
        }

        public static async Task<string> EncryptSPToken(string input)
        {
            byte[] encrypted;
            byte[] IV;
            byte[] Salt = GetSalt();
            string password = "Apps4Pro";
            byte[] Key = CreateKey(password, Salt);
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.Padding = PaddingMode.PKCS7;
                aesAlg.Mode = CipherMode.CBC;

                aesAlg.GenerateIV();
                IV = aesAlg.IV;

                var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(input);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            byte[] combinedIvSaltCt = new byte[Salt.Length + IV.Length + encrypted.Length];
            Array.Copy(Salt, 0, combinedIvSaltCt, 0, Salt.Length);
            Array.Copy(IV, 0, combinedIvSaltCt, Salt.Length, IV.Length);
            Array.Copy(encrypted, 0, combinedIvSaltCt, Salt.Length + IV.Length, encrypted.Length);

            return Convert.ToBase64String(combinedIvSaltCt.ToArray());
        }

        public static async Task<string> DecryptSPToken(string input)
        {
            byte[] inputAsByteArray;
            string plaintext = null;
            string password = "Apps4Pro";
            try
            {
                inputAsByteArray = Convert.FromBase64String(input);

                byte[] Salt = new byte[32];
                byte[] IV = new byte[16];
                byte[] Encoded = new byte[inputAsByteArray.Length - Salt.Length - IV.Length];

                Array.Copy(inputAsByteArray, 0, Salt, 0, Salt.Length);
                Array.Copy(inputAsByteArray, Salt.Length, IV, 0, IV.Length);
                Array.Copy(inputAsByteArray, Salt.Length + IV.Length, Encoded, 0, Encoded.Length);

                byte[] Key = CreateKey(password, Salt);

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = Key;
                    aesAlg.IV = IV;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (var msDecrypt = new MemoryStream(Encoded))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                plaintext = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }

                return plaintext;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public static byte[] CreateKey(string password, byte[] salt)
        {
            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
                return rfc2898DeriveBytes.GetBytes(32);
        }

        private static byte[] GetSalt()
        {
            var salt = new byte[32];
            using (var random = new RNGCryptoServiceProvider())
            {
                random.GetNonZeroBytes(salt);
            }

            return salt;
        }

        //public static async Task<Config> ReadDataFromJSON(string filePath, string fileName)
        //{
        //    try
        //    {
        //        string jsonFileName = fileName + ".json";
        //        var JsonPath = Path.Combine(filePath, jsonFileName);
        //        //var JsonPath = "./config.json";
        //        string text = System.IO.File.ReadAllText(JsonPath);
        //        Config json = JsonConvert.DeserializeObject<Config>(text);
        //        return json;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public static async Task WriteDataInJSON(string filePath,string fileName, Config value)
        //{
        //    try
        //    {
        //        string jsonFileName = fileName + ".json";
        //        var JSONPath = Path.Combine(filePath, jsonFileName);
        //        //string text = System.IO.File.ReadAllText(JSONPath);
        //        string json = JsonConvert.SerializeObject(value);
        //        _readWriteLock.EnterWriteLock();
        //        try
        //        {
        //            // Append text to the file
        //            using (var file = new StreamWriter(JSONPath, false))
        //            {
        //                file.WriteLine(json);
        //                file.Close();
        //            }
        //        }
        //        finally
        //        {
        //            // Release lock
        //            _readWriteLock.ExitWriteLock();
        //        }
                
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
    }
}
