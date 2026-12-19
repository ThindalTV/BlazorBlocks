using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals.Configuration;
using BlazorBlocks.Models;

namespace BlazorBlocks.Internals;

/// <summary>Reads and writes the saved JSON of a page. The format is described in docs/json-format.md.</summary>
internal static class PageJson
{
    private const int Version = 1;

    private static readonly JsonDocumentOptions ParseOptions = new() { AllowDuplicateProperties = false };

    // Used for the data of each block. Enums are saved by name, so reordering them does not change old pages.
    private static readonly JsonSerializerOptions DataOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) },
    };

    public static string Write(BlazorBlocksModel page, EditorConfiguration configuration)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteNumber("version", Version);
            writer.WriteStartArray("groups");
            foreach (var group in page.Groups)
            {
                writer.WriteStartObject();
                writer.WriteString("layout", group.LayoutId);
                writer.WriteStartArray("columns");
                foreach (var column in group.Columns)
                {
                    writer.WriteStartObject();
                    writer.WriteNumber("width", column.Width);
                    writer.WriteStartArray("blocks");
                    foreach (var block in column.Blocks)
                    {
                        WriteBlock(writer, block.Block, configuration);
                    }

                    writer.WriteEndArray();
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
    }

    private static void WriteBlock(Utf8JsonWriter writer, BaseBlockModel block, EditorConfiguration configuration)
    {
        if (block is UnknownBlockModel unknown)
        {
            unknown.Json.WriteTo(writer);
            return;
        }

        writer.WriteStartObject();
        writer.WriteString("type", configuration.GetBlock(block).TypeId);
        writer.WritePropertyName("data");
        JsonSerializer.Serialize(writer, block, block.GetType(), DataOptions);
        writer.WriteEndObject();
    }

    /// <exception cref="BlazorBlocksFormatException">The JSON is invalid or of an unsupported version.</exception>
    public static BlazorBlocksModel Read(string json, EditorConfiguration configuration)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json, documentOptions: ParseOptions);
        }
        catch (JsonException e)
        {
            throw new BlazorBlocksFormatException($"The page is not valid JSON. {e.Message}", e);
        }

        var root = AsObject(node, "$");
        CheckVersion(root);

        return new BlazorBlocksModel
        {
            Groups = ReadArray(root, "groups", "$", (group, groupPath) => new EditorGroupModel
            {
                LayoutId = ReadString(group, "layout", groupPath),
                Columns = ReadArray(group, "columns", groupPath, (column, columnPath) => new EditorColumnModel
                {
                    Width = ReadWidth(column, columnPath),
                    Blocks = ReadArray(column, "blocks", columnPath, (block, blockPath) => new EditorBlockModel
                    {
                        Block = ReadBlock(block, blockPath, configuration),
                    }),
                }),
            }),
        };
    }

    private static void CheckVersion(JsonObject root)
    {
        if (root["version"] is not JsonValue value || !value.TryGetValue<int>(out var version) || version < 1)
        {
            throw Invalid("$.version", "must be a whole number from 1");
        }

        if (version > Version)
        {
            throw new BlazorBlocksFormatException(
                $"The page was saved in version {version} of the BlazorBlocks JSON format, but this version of BlazorBlocks " +
                $"only reads up to version {Version}. Update the BlazorBlocks package to load it.");
        }
    }

    private static int ReadWidth(JsonObject column, string path) =>
        column["width"] is JsonValue value && value.TryGetValue<int>(out var width) && width is >= 1 and <= GroupColumn.MaxWidth
            ? width
            : throw Invalid($"{path}.width", $"must be a whole number from 1 to {GroupColumn.MaxWidth}");

    private static BaseBlockModel ReadBlock(JsonObject block, string path, EditorConfiguration configuration)
    {
        var typeId = ReadString(block, "type", path);
        if (configuration.FindBlock(typeId) is not { } registration)
        {
            return new UnknownBlockModel(typeId, block);
        }

        if (block["data"] is not { } data)
        {
            throw Invalid($"{path}.data", "must have a value");
        }

        try
        {
            return (BaseBlockModel)data.Deserialize(registration.ModelType, DataOptions)!;
        }
        catch (JsonException e)
        {
            throw new BlazorBlocksFormatException($"{path}.data is not valid for a '{typeId}' block. {e.Message}", e);
        }
    }

    private static List<T> ReadArray<T>(JsonObject parent, string name, string path, Func<JsonObject, string, T> readItem)
    {
        if (parent[name] is not JsonArray array)
        {
            throw Invalid($"{path}.{name}", "must be an array");
        }

        var items = new List<T>(array.Count);
        for (var i = 0; i < array.Count; i++)
        {
            var itemPath = string.Create(CultureInfo.InvariantCulture, $"{path}.{name}[{i}]");
            items.Add(readItem(AsObject(array[i], itemPath), itemPath));
        }

        return items;
    }

    private static string ReadString(JsonObject parent, string name, string path) =>
        parent[name] is JsonValue value && value.TryGetValue<string>(out var text) && !string.IsNullOrWhiteSpace(text)
            ? text
            : throw Invalid($"{path}.{name}", "must be a string that is not blank");

    private static JsonObject AsObject(JsonNode? node, string path) =>
        node as JsonObject ?? throw Invalid(path, "must be an object");

    private static BlazorBlocksFormatException Invalid(string path, string requirement) =>
        new($"The page does not follow the BlazorBlocks JSON format: {path} {requirement}.");
}
