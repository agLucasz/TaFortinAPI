namespace TaFortin.Shared.Settings
{
    public class AnthropicSettings
    {
        public const string SectionName = "Anthropic";

        /// <summary>
        /// Chave da API da Anthropic. Configure via user-secrets em desenvolvimento ou variável de
        /// ambiente (<c>Anthropic__ApiKey</c>) em produção; vazia, o SDK usa <c>ANTHROPIC_API_KEY</c>.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = "claude-opus-5-5";

        public int MaxTokens { get; set; } = 16000;
    }
}
