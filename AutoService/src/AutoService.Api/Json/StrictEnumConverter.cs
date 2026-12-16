using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutoService.Api.Json;

/// <summary>
/// Читает значение перечисления только по одному названию или числу из перечисления.
/// Стандартный конвертер принимает и строки вида "A, B", объединяя значения через побитовое ИЛИ
/// </summary>
/// <typeparam name="TEnum">Тип перечисления</typeparam>
public class StrictEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    /// <inheritdoc />
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var name = reader.GetString();
            var match = Enum.GetNames<TEnum>()
                .FirstOrDefault(item => string.Equals(item, name, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
            {
                return Enum.Parse<TEnum>(match);
            }
        }
        else if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var number))
        {
            var value = (TEnum)Enum.ToObject(typeof(TEnum), number);
            if (Enum.IsDefined(value))
            {
                return value;
            }
        }

        throw new JsonException($"Недопустимое значение перечисления {typeof(TEnum).Name}");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
