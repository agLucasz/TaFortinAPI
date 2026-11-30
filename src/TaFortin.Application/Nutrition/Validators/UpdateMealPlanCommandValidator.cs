using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands.UpdateMealPlan;

namespace TaFortin.Application.Nutrition.Validators
{
    public class UpdateMealPlanCommandValidator : MealPlanCommandValidatorBase<UpdateMealPlanCommand>
    {
        public UpdateMealPlanCommandValidator(IFoodRepository foodRepository)
            : base(foodRepository)
        {
        }
    }
}
