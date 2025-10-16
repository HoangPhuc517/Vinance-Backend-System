namespace ExpenseAssistant.Domain.Options
{
    public class RSAOptions
    {
        public string PublicKeyPath { get; set; }
        public string PrivateKeyPath { get; set; }

        public const string SectionName = "RSASettings";
    }
}
