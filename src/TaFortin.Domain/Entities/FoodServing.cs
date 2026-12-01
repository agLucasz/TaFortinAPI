namespace TaFortin.Domain.Entities
{
    /// <summary>Medida caseira de um alimento (ex.: "1 unidade" = 50 g).</summary>
    public class FoodServing
    {
        public int FoodServingId { get; set; }
        public int FoodId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; } // grams
    }
}
