using System.Text.Json;
using System.Text.Json.Serialization;

namespace ObjectVault.CleanArchitecture.Application.Converters
{
    public class DecimalNullableJsonConverter : JsonConverter<decimal?>
    {
        public override decimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetDecimal(out var value))
                return value;
            if (reader.TokenType == JsonTokenType.String && decimal.TryParse(reader.GetString(), out var result))
                return result;
            if (reader.TokenType == JsonTokenType.Null)
                return null;
            throw new JsonException($"Unable to convert to decimal: {reader.GetString()}");
        }

        public override void Write(Utf8JsonWriter writer, decimal? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}
