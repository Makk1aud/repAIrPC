using System.Text.Json.Serialization;

namespace RepairPC.RequestProcessingService.Qwen.Entities;

public sealed record MessageContent
{
    public required string Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    [JsonPropertyName("image_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImageUrl? ImageUrl { get; init; }

    public static MessageContent FromText(string text) =>
        new()
        {
            Type = "text",
            Text = text
        };

    public static MessageContent FromImage(string url) =>
        new()
        {
            Type = "image_url",
            ImageUrl = new ImageUrl(url)
        };
}

public sealed record ImageUrl(string Url);