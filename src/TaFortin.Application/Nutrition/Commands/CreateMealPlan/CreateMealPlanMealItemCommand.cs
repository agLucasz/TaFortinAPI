using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.Commands.CreateMealPlan
{
    public class CreateMealPlanMealItemCommand
    {
        public MealType MealType { get; set; }
        public TimeOnly? Time { get; set; }
        public List<CreateMealPlanFoodItemCommand> Items { get; set; } = new();
    }
}
