using System.Text.Json;
using System.Text.Json.Serialization;

namespace ContactManager.API.JsonConverter;

public class EmptyStringToNullableDateOnlyConverter : JsonConverter<DateOnly?>
{
	public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.String)
		{
			string? value = reader.GetString();
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}

			if (DateOnly.TryParse(value, out DateOnly date))
			{
				return date;
			}
		}

		if (reader.TokenType == JsonTokenType.Null)
		{
			return null;
		}

		throw new JsonException($"Не удалось преобразовать значение в DateOnly?.");

	}

	public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
	{
		if (value.HasValue)
		{
			writer.WriteStringValue(value.Value.ToString("o"));
		}
		else
		{
			writer.WriteNullValue();
		}
	}
}
