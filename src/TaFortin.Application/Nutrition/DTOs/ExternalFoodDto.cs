namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Produto encontrado no Open Food Facts, ainda não importado.</summary>
    public class ExternalFoodDto
    {
        /// <summary>Código de barras, usado para importar o produto.</summary>
        public string ExternalId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Brand { get; set; }
    }
}
