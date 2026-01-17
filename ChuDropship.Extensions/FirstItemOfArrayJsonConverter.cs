using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace ChuDropship.Extensions;

public class FirstItemOfArrayJsonConverter<T> : JsonConverter
{
    /// <summary>
    /// Determines whether this instance can convert the specified object type.
    /// </summary>
    /// <param name="objectType">Type of the object.</param>
    /// <returns><c>true</c> if this instance can convert the specified object type; otherwise, <c>false</c>.</returns>
    public override Boolean CanConvert(Type objectType)
    {
        return (objectType == typeof(List<T>));
    }

    /// <summary>
    /// Reads the JSON representation of the object.
    /// </summary>
    /// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> to read from.</param>
    /// <param name="objectType">Type of the object.</param>
    /// <param name="existingValue">The existing value of object being read.</param>
    /// <param name="serializer">The calling serializer.</param>
    /// <returns>The object value.</returns>
    public override Object? ReadJson(JsonReader reader, Type objectType, Object? existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);

        if (token.Type == JTokenType.Array)
        {
            if (token.Any())
            {
                JToken? firstToken = token.First;

                if (firstToken != null)
                {
                    return firstToken.ToObject<T>();
                }
            }
        }

        return token.ToObject<T>();
    }

    /// <summary>
    /// Writes the JSON representation of the object.
    /// </summary>
    /// <param name="writer">The <see cref="T:Newtonsoft.Json.JsonWriter" /> to write to.</param>
    /// <param name="value">The value.</param>
    /// <param name="serializer">The calling serializer.</param>
    public override void WriteJson(JsonWriter writer, Object? value, JsonSerializer serializer)
    {
        if (value != null)
        {
            serializer.Serialize(writer, value);
        }
    }

    /// <summary>
    /// Gets the can write.
    /// </summary>
    /// <value>The can write.</value>
    public override Boolean CanWrite => false;
}
