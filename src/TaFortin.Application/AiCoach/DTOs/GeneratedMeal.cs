using TaFortin.Domain.Enums;

namespace TaFortin.Application.AiCoach.DTOs
{
    public class GeneratedMeal
    {
        public MealType MealType { get; set; }
        public TimeOnly? Time { get; set; }
        public List<GeneratedMealItem> Items { get; set; } = new();
    }
}
