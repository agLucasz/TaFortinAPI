namespace TaFortin.Application.Nutrition.Commands.CreateFood
{
    /// <summary>Medida caseira do alimento (ex.: "1 fatia" = 25 g).</summary>
    public class FoodServingItemCommand
    {
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; } // grams
    }
}
