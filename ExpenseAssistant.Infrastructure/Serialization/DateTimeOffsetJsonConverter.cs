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

            if (DateTime.TryParseExact(
                    str,
                    Format,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                // ép luôn offset +7 (giờ Việt Nam)
                return new DateTimeOffset(date, TimeSpan.FromHours(7));
            }

            throw new JsonException($"Invalid DateTimeOffset format: {str}");
        }

        public override void Write(
            Utf8JsonWriter writer,
            DateTimeOffset value,
            JsonSerializerOptions options)
        {
            // luôn xuất ra theo giờ Việt Nam (offset +7)
            var vietnamTime = value.ToOffset(TimeSpan.FromHours(7));
            writer.WriteStringValue(vietnamTime.ToString(Format, CultureInfo.InvariantCulture));
        }
    }
}
