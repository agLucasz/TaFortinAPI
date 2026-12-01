namespace TaFortin.Application.Nutrition.DTOs
{
    public class FoodServingDto
    {
        public int FoodServingId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; } // grams
    }
}
