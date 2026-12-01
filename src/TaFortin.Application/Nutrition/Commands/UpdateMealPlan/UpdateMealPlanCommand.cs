using MediatR;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Commands.UpdateMealPlan
{
    /// <summary>Substitui metas, refeições e alimentos do plano alimentar ativo do usuário.</summary>
    public class UpdateMealPlanCommand : IRequest<MealPlanDto>, IMealPlanCommand
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CalorieTarget { get; set; }
        public int ProteinTarget { get; set; }
        public int CarbohydrateTarget { get; set; }
        public int FatTarget { get; set; }

        /// <summary>Meta de água em ml; <c>null</c> usa a sugerida pelo peso.</summary>
        public int? WaterTarget { get; set; }
        public List<CreateMealPlanMealItemCommand> Meals { get; set; } = new();
    }
}
