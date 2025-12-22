namespace ExpenseAssistant.Application.Services
{
    public interface IRsaService
    {
        string Encrypt(string plainText);
        string Decrypt(string base64Cipher);
        byte[] DecryptImage(byte[] encryptedPayloadBytes, string hexAesKey);
    }
}
