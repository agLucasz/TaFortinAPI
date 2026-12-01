using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Common.Models;
using TaFortin.Shared.Settings;

namespace TaFortin.Infrastructure.ExternalServices.Nutrition
{
    public class OpenFoodFactsService : IOpenFoodFactsService
    {
        private const string ServiceName = "Open Food Facts";
        private const string ProductFields = "code,product_name,product_name_pt,brands,nutriments,serving_quantity";
        private const string SearchFields = "code,product_name,product_name_pt,brands";

        private readonly HttpClient _httpClient;
        private readonly OpenFoodFactsSettings _settings;
        private readonly ILogger<OpenFoodFactsService> _logger;

        public OpenFoodFactsService(HttpClient httpClient, OpenFoodFactsSettings settings, ILogger<OpenFoodFactsService> logger)
        {
            _httpClient = httpClient;
            _settings = settings;
            _logger = logger;
        }

        public async Task<IReadOnlyList<OpenFoodFactsSearchHit>> SearchAsync(string search, int pageSize, CancellationToken cancellationToken = default)
        {
            // Busca só produtos vendidos no Brasil, com o nome em português quando houver.
            var query = Uri.EscapeDataString($"{search} countries:\"en:brazil\"");
            var url = new Uri(new Uri(_settings.SearchBaseUrl), $"search?q={query}&page_size={pageSize}&langs=pt&fields={SearchFields}");

            using var document = await GetJsonAsync(url, allowNotFound: false, cancellationToken);
            return document is null ? Array.Empty<OpenFoodFactsSearchHit>() : OpenFoodFactsMapper.MapSearch(document.RootElement);
        }

        public async Task<OpenFoodFactsProduct?> GetByBarcodeAsync(string barcode, CancellationToken cancellationToken = default)
        {
            var url = new Uri(new Uri(_settings.BaseUrl), $"api/v2/product/{Uri.EscapeDataString(barcode)}?fields={ProductFields}");

            using var document = await GetJsonAsync(url, allowNotFound: true, cancellationToken);
            return document is null ? null : OpenFoodFactsMapper.MapProduct(document.RootElement);
        }

        private async Task<JsonDocument?> GetJsonAsync(Uri url, bool allowNotFound, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;

            try
            {
                response = await _httpClient.GetAsync(url, cancellationToken);
            }
            catch (Exception exception)
                when (exception is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Falha ao consultar o Open Food Facts ({Url}).", url);
                throw new ExternalServiceException(ServiceName, exception);
            }

            using (response)
            {
                if (allowNotFound && response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("O Open Food Facts respondeu {StatusCode} ({Url}).", (int)response.StatusCode, url);
                    throw new ExternalServiceException(ServiceName);
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                try
                {
                    return JsonDocument.Parse(content);
                }
                catch (JsonException exception)
                {
                    // Em manutenção o serviço devolve uma página HTML com status 200.
                    _logger.LogError(exception, "Resposta inesperada do Open Food Facts ({Url}).", url);
                    throw new ExternalServiceException(ServiceName, exception);
                }
            }
        }
    }
}
