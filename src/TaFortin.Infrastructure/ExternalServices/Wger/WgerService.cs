using Microsoft.Extensions.Logging;
using System.Text.Json;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Common.Models;

namespace TaFortin.Infrastructure.ExternalServices.Wger
{
    public class WgerService : IWgerService
    {
        private const string ServiceName = "WGER";
        private const int EnglishLanguageId = 2;
       
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly ILogger<WgerService> _logger;

        public WgerService(HttpClient httpClient, ILogger<WgerService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<WgerExercisePage> GetExercisesAsync(int limit, int offset, CancellationToken cancellationToken = default)
        {
            using var response = await SendAsync(limit, offset, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "O WGER respondeu {StatusCode} ao listar exercícios (limit={Limit}, offset={Offset}).",
                    (int)response.StatusCode,
                    limit,
                    offset);

                throw new ExternalServiceException(ServiceName);
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var paged = Deserialize(content, limit, offset);

            var exercises = paged?.Results.Select(MapToWgerExercise).ToList() ?? new List<WgerExercise>();
            var hasMore = paged?.Next is not null;

            return new WgerExercisePage(exercises, hasMore);
        }

        private async Task<HttpResponseMessage> SendAsync(int limit, int offset, CancellationToken cancellationToken)
        {
            try
            {
                return await _httpClient.GetAsync(
                    $"exerciseinfo/?limit={limit}&offset={offset}&language={EnglishLanguageId}",
                    cancellationToken);
            }
            catch (Exception exception)
                when (exception is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Falha ao consultar exercícios no WGER (limit={Limit}, offset={Offset}).", limit, offset);
                throw new ExternalServiceException(ServiceName, exception);
            }
        }

        private WgerPagedResponse<WgerExerciseInfoResponse>? Deserialize(string content, int limit, int offset)
        {
            try
            {
                return JsonSerializer.Deserialize<WgerPagedResponse<WgerExerciseInfoResponse>>(content, SerializerOptions);
            }
            catch (JsonException exception)
            {
                _logger.LogError(exception, "Resposta inesperada do WGER ao listar exercícios (limit={Limit}, offset={Offset}).", limit, offset);
                throw new ExternalServiceException(ServiceName, exception);
            }
        }

        private static WgerExercise MapToWgerExercise(WgerExerciseInfoResponse raw)
        {
            var translation = raw.Translations.FirstOrDefault(t => t.Language == EnglishLanguageId);
            return new WgerExercise
            {
                ExternalId = raw.Id,
                Name = translation?.Name ?? string.Empty,
                Description = translation?.Description ?? string.Empty,
                CategoryId = raw.Category.Id,
                CategoryName = raw.Category.Name,
                ImageUrl = raw.Images.FirstOrDefault(i => i.IsMain)?.Image
            };
        }
    }
}
