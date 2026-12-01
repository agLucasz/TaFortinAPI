using TaFortin.Application.Nutrition.Commands.CreateMealPlan;

namespace TaFortin.Application.Nutrition.Commands
{
    public interface IMealPlanCommand
    {
        int UserId { get; }
        string Name { get; }
        int CalorieTarget { get; }
        int ProteinTarget { get; }
        int CarbohydrateTarget { get; }
        int FatTarget { get; }
        int? WaterTarget { get; }
        List<CreateMealPlanMealItemCommand> Meals { get; }
    }
}
