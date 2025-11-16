
namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class InvoiceBuilder : BaseEntityBuilder<Invoice>
	{
		public InvoiceBuilder()
		{
			Entity = new Invoice
			{
				ImageByte = new byte[] { 1, 2, 3, 4 },
				Type = "image/jpeg",
				AESKey = "test-aes-key",
				SizeNumberKb = 100.5,
				TransactionId = Guid.NewGuid()
			};
		}

		public InvoiceBuilder WithTransactionId(Guid transactionId)
		{
			Entity.TransactionId = transactionId;
			return this;
		}

		public InvoiceBuilder WithTransaction(Transaction transaction)
		{
			Entity.TransactionId = transaction.Id;
			Entity.Transaction = transaction;
			return this;
		}

		public InvoiceBuilder WithImageByte(byte[] imageByte)
		{
			Entity.ImageByte = imageByte;
			return this;
		}

		public InvoiceBuilder WithType(string type)
		{
			Entity.Type = type;
			return this;
		}

		public InvoiceBuilder WithAESKey(string aesKey)
		{
			Entity.AESKey = aesKey;
			return this;
		}

		public InvoiceBuilder WithSizeNumberKb(double sizeNumberKb)
		{
			Entity.SizeNumberKb = sizeNumberKb;
			return this;
		}

		public override Invoice Build() => Entity;
	}
}

