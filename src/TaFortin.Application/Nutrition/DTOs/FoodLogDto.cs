using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.DTOs
{
    public class FoodLogDto
    {
        public int FoodLogId { get; set; }
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public MealType MealType { get; set; }
        public decimal Quantity { get; set; } // grams
        public DateOnly Date { get; set; }
        public NutrientsDto Nutrients { get; set; } = new();
    }
}
