using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseAssistant.Infrastructure.Serialization
{
    public class DateTimeOffsetJsonConverter : JsonConverter<DateTimeOffset>
    {
        private const string Format = "dd/MM/yyyy";

        public override DateTimeOffset Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            var str = reader.GetString();

            if (DateTimeOffset.TryParseExact(
                str,
                Format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            {
                return new DateTimeOffset(date.DateTime, TimeSpan.Zero);
            }

            throw new JsonException($"Invalid DateTimeOffset format: {str}");
        }

        public override void Write(
            Utf8JsonWriter writer,
            DateTimeOffset value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToOffset(TimeSpan.FromHours(7)).ToString(Format));
        }
    }
}
