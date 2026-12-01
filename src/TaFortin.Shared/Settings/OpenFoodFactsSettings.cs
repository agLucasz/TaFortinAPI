namespace TaFortin.Shared.Settings
{
    public class OpenFoodFactsSettings
    {
        public const string SectionName = "OpenFoodFacts";

        /// <summary>API de produtos (consulta por código de barras).</summary>
        public string BaseUrl { get; set; } = "https://world.openfoodfacts.org/";

        /// <summary>Serviço de busca por nome (search-a-licious).</summary>
        public string SearchBaseUrl { get; set; } = "https://search.openfoodfacts.org/";

        /// <summary>O Open Food Facts pede que cada aplicação se identifique no User-Agent.</summary>
        public string UserAgent { get; set; } = "TaFortin/1.0";

        public int TimeoutInSeconds { get; set; } = 10;
    }
}
