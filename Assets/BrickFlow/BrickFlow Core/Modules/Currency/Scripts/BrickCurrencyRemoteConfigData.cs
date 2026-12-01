using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BrickFlow
{
    [System.Serializable]
    [JsonConverter(typeof(CurrencyContainerConverter))]
    public class BrickCurrencyRemoteConfigData : BrickRemoteConfigData
    {
        public override string Key => "currencies";
        public override bool PrettyPrint => true;

        [JsonProperty("defaultCount")]
        public List<Dictionary<string, int>> SerializedList => GenerateSerializedList();

        [JsonIgnore]
        public List<BrickCurrency> array = new()
        {
            new BrickCurrency { name = "Coins", defaultCount = 0 },
        };

        private List<Dictionary<string, int>> GenerateSerializedList()
        {
            List<Dictionary<string, int>> list = new List<Dictionary<string, int>>();
            foreach (BrickCurrency c in array)
            {
                list.Add(new Dictionary<string, int> { [c.name] = c.defaultCount });
            }

            return list;
        }

        public BrickCurrency GetCurrencyOverride(BrickCurrencyType currencyType)
        {
            if (array != null)
            {
                string currencyName = currencyType.ToString();
                foreach (BrickCurrency currency in array)
                {
                    if (currency.name == currencyName)
                    {
                        return currency;
                    }
                }
            }

            return null;
        }

        public class CurrencyContainerConverter : JsonConverter<BrickCurrencyRemoteConfigData>
        {
            public override void WriteJson(JsonWriter writer, BrickCurrencyRemoteConfigData value, JsonSerializer serializer)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("defaultCount");
                writer.WriteStartArray();

                foreach (var currency in value.array)
                {
                    writer.WriteStartObject();
                    writer.WritePropertyName(currency.name);
                    writer.WriteValue(currency.defaultCount);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }

            public override BrickCurrencyRemoteConfigData ReadJson(JsonReader reader, Type objectType, BrickCurrencyRemoteConfigData existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                BrickCurrencyRemoteConfigData container = new BrickCurrencyRemoteConfigData();
                container.array.Clear();

                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.PropertyName && (string)reader.Value == "defaultCount")
                    {
                        reader.Read(); // Move to StartArray

                        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
                        {
                            if (reader.TokenType == JsonToken.StartObject)
                            {
                                reader.Read(); // Move to PropertyName
                                string name = reader.Value.ToString();
                                reader.Read(); // Move to Value
                                int count = Convert.ToInt32(reader.Value);
                                reader.Read(); // Move to EndObject

                                container.array.Add(new BrickCurrency { name = name, defaultCount = count });
                            }
                        }
                    }

                    if (reader.TokenType == JsonToken.EndObject)
                        break;
                }

                return container;
            }
        }

        [System.Serializable]
        public class BrickCurrency
        {
            public string name;
            public int defaultCount;
        }
    }
}
