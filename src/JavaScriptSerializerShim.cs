using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace System.Web.Script.Serialization
{
    // Drop-in replacement for the .NET Framework JavaScriptSerializer, backed by
    // System.Text.Json. Mirrors the legacy wire contract so existing code is unchanged:
    //   objects -> Dictionary<string, object>, arrays -> object[], ints -> Int32/Int64,
    //   decimals -> Double, strings -> string.
    public class JavaScriptSerializer
    {
        private int _maxJsonLength = 4 * 1024 * 1024;

        // Kept for source compatibility; System.Text.Json has no hard cap.
        public int MaxJsonLength
        {
            get { return _maxJsonLength; }
            set { _maxJsonLength = value; }
        }

        public bool RecursionLimit { get; set; }

        private static readonly JsonSerializerOptions Options = CreateOptions();

        private static JsonSerializerOptions CreateOptions()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = false
            };
            options.Converters.Add(new ObjectConverter());
            return options;
        }

        public T Deserialize<T>(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("input cannot be null or empty.", "input");
            }
            return JsonSerializer.Deserialize<T>(input, Options);
        }

        public object Deserialize(string input, Type targetType)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("input cannot be null or empty.", "input");
            }
            if (targetType == null) throw new ArgumentNullException("targetType");
            return JsonSerializer.Deserialize(input, targetType, Options);
        }

        public string Serialize(object obj)
        {
            return JsonSerializer.Serialize(obj, Options);
        }

        private sealed class ObjectConverter : JsonConverter<object>
        {
            public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return ReadValue(ref reader, options);
            }

            public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            {
                if (value == null)
                {
                    writer.WriteNullValue();
                    return;
                }
                JsonSerializer.Serialize(writer, value, value.GetType(), options);
            }

            private static object ReadValue(ref Utf8JsonReader reader, JsonSerializerOptions options)
            {
                switch (reader.TokenType)
                {
                    case JsonTokenType.Null:
                    case JsonTokenType.None:
                        return null;
                    case JsonTokenType.String:
                        return reader.GetString();
                    case JsonTokenType.True:
                        return true;
                    case JsonTokenType.False:
                        return false;
                    case JsonTokenType.Number:
                        int intVal;
                        if (reader.TryGetInt32(out intVal)) return intVal;
                        long longVal;
                        if (reader.TryGetInt64(out longVal)) return longVal;
                        double dblVal;
                        if (reader.TryGetDouble(out dblVal)) return dblVal;
                        return reader.GetDouble();
                    case JsonTokenType.StartObject:
                        Dictionary<string, object> dict = new Dictionary<string, object>(StringComparer.Ordinal);
                        while (reader.Read())
                        {
                            if (reader.TokenType == JsonTokenType.EndObject) break;
                            string key = reader.GetString();
                            reader.Read();
                            dict[key] = ReadValue(ref reader, options);
                        }
                        return dict;
                    case JsonTokenType.StartArray:
                        List<object> list = new List<object>();
                        while (reader.Read())
                        {
                            if (reader.TokenType == JsonTokenType.EndArray) break;
                            list.Add(ReadValue(ref reader, options));
                        }
                        return list.ToArray();
                    default:
                        throw new JsonException("Unsupported token: " + reader.TokenType);
                }
            }
        }
    }
}
