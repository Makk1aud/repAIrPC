using Microsoft.Extensions.Options;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Qwen.Entities;

namespace RepairPC.RequestProcessingService.Qwen;

internal sealed class QwenService : IQuestionProcessingService
{
    private readonly HttpClient _httpClient;
    private readonly QwenOptions _options;
    
    public QwenService(IOptions<QwenOptions> options, HttpClient httpClient)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync(
                "/health", cancellationToken);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content
                .ReadFromJsonAsync<HealthResponse>(cancellationToken);

            return (bool)result?.IsSuccess;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }
    
    public async Task<string> SendMessageAsync(
        string message,
        IReadOnlyCollection<string> imageUrls,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var content = new List<MessageContent>(imageUrls.Count + 1)
        {
            MessageContent.FromText(message)
        };

        content.AddRange(imageUrls.Select(MessageContent.FromImage));

        var request = new ChatRequest
        {
            Model = _options.ModelName,
            Messages =
            [
                new ChatMessage("user", content)
            ]
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/v1/chat/completions",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<ChatResponse>(cancellationToken);

        var answer = result?.Choices?.FirstOrDefault()?.Message?.Content;

        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidOperationException(
                "Qwen returned an empty response.");

        return answer;
    }
}