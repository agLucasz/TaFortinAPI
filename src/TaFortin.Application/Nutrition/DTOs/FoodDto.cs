namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Alimento do catálogo; valores por 100 g.</summary>
    public class FoodDto
    {
        public int FoodId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }
    }
}
