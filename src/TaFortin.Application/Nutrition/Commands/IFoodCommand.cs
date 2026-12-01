using TaFortin.Application.Nutrition.Commands.CreateFood;

namespace TaFortin.Application.Nutrition.Commands
{
    public interface IFoodCommand
    {
        int UserId { get; }
        string Name { get; }
        decimal Calories { get; }
        decimal Protein { get; }
        decimal Carbohydrates { get; }
        decimal Fat { get; }
        List<FoodServingItemCommand> Servings { get; }
    }
}
