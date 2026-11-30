using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Uma refeição do dia: o que o plano prevê e o que foi registrado.</summary>
    public class DailyMealDto
    {
        public MealType MealType { get; set; }
        public TimeOnly? Time { get; set; }
        public List<MealItemDto> PlannedItems { get; set; } = new();
        public NutrientsDto PlannedNutrients { get; set; } = new();
        public List<FoodLogDto> Logs { get; set; } = new();
        public NutrientsDto ConsumedNutrients { get; set; } = new();
    }
}
