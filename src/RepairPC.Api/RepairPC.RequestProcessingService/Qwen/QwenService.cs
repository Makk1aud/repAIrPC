using Microsoft.Extensions.Options;
using System.Text.Json;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Prompt;
using RepairPC.RequestProcessingService.Qwen.Entities;
using RepairPC.Shared.Exceptions;

namespace RepairPC.RequestProcessingService.Qwen;

internal sealed class QwenService(
    IOptions<QwenOptions> options,
    HttpClient httpClient,
    ILogger<QwenService> logger) : IQuestionProcessingService
{
    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));

        try
        {
            using var response = await httpClient.GetAsync("/health", timeout.Token);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Qwen health check returned HTTP {StatusCode}", (int)response.StatusCode);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<HealthResponse>(timeout.Token);
            if (result?.IsSuccess == true)
                return true;

            logger.LogWarning("Qwen health check did not report a ready model");
            return false;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning("Qwen health check failed with {HttpRequestError}", ex.HttpRequestError);
            return false;
        }
        catch (JsonException)
        {
            logger.LogWarning("Qwen health check returned invalid JSON");
            return false;
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Qwen health check timed out");
            return false;
        }
    }
    
    public async Task<string> SendMessageAsync(
        string message,
        IReadOnlyCollection<string> imageUrls,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var userContent = new List<MessageContent>(imageUrls.Count + 1)
        {
            MessageContent.FromText(message)
        };

        userContent.AddRange(imageUrls.Select(MessageContent.FromImage));

        var request = new ChatRequest
        {
            Model = options.Value.ModelName,
            Messages =
            [
                new ChatMessage("system",
                [
                    MessageContent.FromText(PromptGenerator.SystemPrompt)
                ]),

                new ChatMessage("user", userContent)
            ]
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync(
                "/v1/chat/completions", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken);
            var answer = result?.Choices?.FirstOrDefault()?.Message?.Content;
            if (string.IsNullOrWhiteSpace(answer))
                throw new DependencyUnavailableException("Qwen returned an empty response.");

            return answer;
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DependencyUnavailableException("Qwen completion timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new DependencyUnavailableException("Qwen completion failed.", ex);
        }
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }
}
