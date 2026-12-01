namespace TaFortin.Application.Common.Models
{
    /// <summary>Produto do Open Food Facts com os valores nutricionais por 100 g.</summary>
    public class OpenFoodFactsProduct
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }

        /// <summary>Gramas da porção declarada no rótulo, quando houver.</summary>
        public decimal? ServingQuantity { get; set; }
    }
}
