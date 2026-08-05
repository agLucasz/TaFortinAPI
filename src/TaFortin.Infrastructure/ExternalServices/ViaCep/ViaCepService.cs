using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Common.Models;
using TaFortin.Shared.Extensions;

namespace TaFortin.Infrastructure.ExternalServices.ViaCep
{
    public class ViaCepService : IViaCepService
    {
        private const string ServiceName = "ViaCEP";
        private const int ZipCodeLength = 8;

        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly ILogger<ViaCepService> _logger;

        public ViaCepService(HttpClient httpClient, ILogger<ViaCepService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ViaCepAddress?> GetAddressByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default)
        {
            var sanitizedZipCode = zipCode.OnlyDigits();
            if (sanitizedZipCode.Length != ZipCodeLength)
            {
                return null;
            }

            using var response = await SendAsync(sanitizedZipCode, cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "O ViaCEP respondeu {StatusCode} na consulta do CEP {ZipCode}.",
                    (int)response.StatusCode,
                    sanitizedZipCode);

                throw new ExternalServiceException(ServiceName);
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var viaCepResponse = Deserialize(content, sanitizedZipCode);

            if (viaCepResponse is null || viaCepResponse.IsError)
            {
                return null;
            }

            return new ViaCepAddress
            {
                ZipCode = viaCepResponse.Cep.OnlyDigits(),
                Street = viaCepResponse.Logradouro ?? string.Empty,
                Neighborhood = viaCepResponse.Bairro ?? string.Empty,
                City = viaCepResponse.Localidade ?? string.Empty,
                State = viaCepResponse.Uf ?? string.Empty,
                StateName = viaCepResponse.Estado ?? string.Empty
            };
        }

        private async Task<HttpResponseMessage> SendAsync(string sanitizedZipCode, CancellationToken cancellationToken)
        {
            try
            {
                return await _httpClient.GetAsync($"ws/{sanitizedZipCode}/json/", cancellationToken);
            }
            catch (Exception exception)
                when (exception is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Falha ao consultar o CEP {ZipCode} no ViaCEP.", sanitizedZipCode);
                throw new ExternalServiceException(ServiceName, exception);
            }
        }

        private ViaCepResponse? Deserialize(string content, string sanitizedZipCode)
        {
            try
            {
                return JsonSerializer.Deserialize<ViaCepResponse>(content, SerializerOptions);
            }
            catch (JsonException exception)
            {
                _logger.LogError(exception, "Resposta inesperada do ViaCEP na consulta do CEP {ZipCode}.", sanitizedZipCode);
                throw new ExternalServiceException(ServiceName, exception);
            }
        }
    }
}
