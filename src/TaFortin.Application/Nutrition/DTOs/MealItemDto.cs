namespace TaFortin.Application.Nutrition.DTOs
{
    public class MealItemDto
    {
        public int MealItemId { get; set; }
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public decimal Quantity { get; set; } // grams
        public NutrientsDto Nutrients { get; set; } = new();
    }
}
