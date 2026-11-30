using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;

namespace TaFortin.Application.Nutrition.Validators
{
    public class CreateMealPlanCommandValidator : MealPlanCommandValidatorBase<CreateMealPlanCommand>
    {
        private readonly IMealPlanRepository _mealPlanRepository;

        public CreateMealPlanCommandValidator(IFoodRepository foodRepository, IMealPlanRepository mealPlanRepository)
            : base(foodRepository)
        {
            _mealPlanRepository = mealPlanRepository;

            RuleFor(x => x.UserId)
                .MustAsync(NotHaveActiveMealPlan)
                .WithMessage("Você já tem um plano alimentar. Edite o plano atual em vez de criar outro.");
        }

        private async Task<bool> NotHaveActiveMealPlan(int userId, CancellationToken cancellationToken)
        {
            return await _mealPlanRepository.GetActiveByUserAsync(userId, cancellationToken) is null;
        }
    }
}
