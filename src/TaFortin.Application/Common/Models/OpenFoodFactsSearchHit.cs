namespace TaFortin.Application.Common.Models
{
    /// <summary>Resultado da busca do Open Food Facts; a tabela nutricional vem só na importação.</summary>
    public class OpenFoodFactsSearchHit
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Brand { get; set; }
    }
}
