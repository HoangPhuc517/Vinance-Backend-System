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
            Console.WriteLine($"Public key path: {_rsaOptions.PublicKeyPath}");

            if (string.IsNullOrWhiteSpace(_rsaOptions.PublicKeyPath))
                throw new Exception("Public key path is null or empty");

            if (!File.Exists(_rsaOptions.PublicKeyPath))
                throw new Exception($"Public key file not found: {_rsaOptions.PublicKeyPath}");

            if (plainText == null)
                throw new Exception("Plain text input is null");

            using var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(_rsaOptions.PublicKeyPath));

            var data = Encoding.UTF8.GetBytes(plainText);
            var encrypted = rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);

            return Convert.ToBase64String(encrypted);
        }

        public string Decrypt(string base64Cipher)
        {
            using var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(_rsaOptions.PrivateKeyPath));

            var data = Convert.FromBase64String(base64Cipher);
            var decrypted = rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);

            return Encoding.UTF8.GetString(decrypted);
        }

        public byte[] DecryptImage(byte[] encryptedBytes, byte[] aesKey)
        {
            byte[] iv = encryptedBytes.Take(16).ToArray();

            byte[] cipher = encryptedBytes.Skip(16).ToArray();

            using var aes = Aes.Create();
            aes.Key = aesKey;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        }
    }
}
