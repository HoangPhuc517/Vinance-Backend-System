namespace ExpenseAssistant.Infrastructure.Services
{
    public class RsaService : IRsaService
    {
        private readonly RSAOptions _rsaOptions;

        public RsaService(IOptions<RSAOptions> rsaOptions)
        {
            _rsaOptions = rsaOptions.Value;
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrWhiteSpace(_rsaOptions.PublicKeyPath))
                throw new Exception("Public key path is null or empty");

            using var rsa = RSA.Create();
            rsa.ImportFromPem(_rsaOptions.PublicKeyPath.Replace("\\n", "\n"));

            var data = Encoding.UTF8.GetBytes(plainText);
            var encrypted = rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);

            return Convert.ToBase64String(encrypted);
        }

        public string Decrypt(string base64Cipher)
        {
            if (string.IsNullOrWhiteSpace(_rsaOptions.PrivateKeyPath))
                throw new Exception("Private key is null");

            using var rsa = RSA.Create();
            rsa.ImportFromPem(_rsaOptions.PrivateKeyPath.Replace("\\n", "\n"));

            var data = Convert.FromBase64String(base64Cipher);
            var decrypted = rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);

            return Encoding.UTF8.GetString(decrypted);
        }

        public byte[] DecryptImage(byte[] encryptedPayloadBytes, string hexAesKey)
        {
            string payload = Encoding.UTF8.GetString(encryptedPayloadBytes);

            if (payload.Length < 32) throw new Exception($"Invalid encrypted payload format: payload length is {payload.Length}, expected at least 32");

            string ivHex = payload.Substring(0, 32);
            string cipherBase64 = payload.Substring(32);

            // Remove any invalid base64 characters (whitespace, newlines, etc.)
            cipherBase64 = cipherBase64.Trim().Replace("\r", "").Replace("\n", "").Replace(" ", "");

            // Validate base64 string
            if (cipherBase64.Length % 4 != 0)
            {
                // Pad with '=' if needed
                int padding = 4 - (cipherBase64.Length % 4);
                cipherBase64 = cipherBase64.PadRight(cipherBase64.Length + padding, '=');
            }

            byte[] aesKey = HexStringToByteArray(hexAesKey);
            byte[] iv = HexStringToByteArray(ivHex);
            byte[] cipher = Convert.FromBase64String(cipherBase64);

            // 3. Giải mã AES
            using var aes = Aes.Create();
            aes.Key = aesKey;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        }

        private static byte[] HexStringToByteArray(string hex)
        {
            if (hex.Length % 2 != 0)
                throw new Exception("Hex string must have an even length");

            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < hex.Length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }
    }
}