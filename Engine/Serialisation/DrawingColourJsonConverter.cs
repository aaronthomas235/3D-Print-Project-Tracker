using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ThreeDPrintProjectTracker.Engine.Serialisation
{
    public class DrawingColorJsonConverter : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("Expected a colour name.");
            }

            string? colourName = reader.GetString();

            if (string.IsNullOrWhiteSpace(colourName))
            {
                throw new JsonException("Colour name cannot be empty.");
            }

            Color colour = Color.FromName(colourName);

            if (!colour.IsKnownColor)
            {
                throw new JsonException($"Unknown colour name: {colourName}");
            }

            return colour;
        }

        public override void Write(
            Utf8JsonWriter writer,
            Color value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Name);
        }
    }
}
