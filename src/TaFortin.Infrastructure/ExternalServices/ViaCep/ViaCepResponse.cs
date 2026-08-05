using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaFortin.Infrastructure.ExternalServices.ViaCep
{
    public class ViaCepResponse
    {
        [JsonPropertyName("cep")]
        public string? Cep { get; set; }

        [JsonPropertyName("logradouro")]
        public string? Logradouro { get; set; }

        [JsonPropertyName("bairro")]
        public string? Bairro { get; set; }

        [JsonPropertyName("localidade")]
        public string? Localidade { get; set; }

        [JsonPropertyName("uf")]
        public string? Uf { get; set; }

        [JsonPropertyName("estado")]
        public string? Estado { get; set; }

        [JsonPropertyName("erro")]
        public JsonElement? Erro { get; set; }

        [JsonIgnore]
        public bool IsError
        {
            get
            {
                if (Erro.HasValue)
                {
                    return Erro.Value.ValueKind switch
                    {
                        JsonValueKind.True => true,
                        JsonValueKind.String => bool.TryParse(Erro.Value.GetString(), out var hasError) && hasError,
                        _ => false
                    };
                }

                return string.IsNullOrWhiteSpace(Localidade) || string.IsNullOrWhiteSpace(Uf);
            }
        }
    }
}
