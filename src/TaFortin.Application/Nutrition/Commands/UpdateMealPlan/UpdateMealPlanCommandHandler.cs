using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.UpdateMealPlan
{
    public class UpdateMealPlanCommandHandler : IRequestHandler<UpdateMealPlanCommand, MealPlanDto>
    {
        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IFoodRepository _foodRepository;

        public UpdateMealPlanCommandHandler(IMealPlanRepository mealPlanRepository, IFoodRepository foodRepository)
        {
            _mealPlanRepository = mealPlanRepository;
            _foodRepository = foodRepository;
        }

        public async Task<MealPlanDto> Handle(UpdateMealPlanCommand request, CancellationToken cancellationToken)
        {
            var existing = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException(nameof(MealPlan), request.UserId);
            }

            var mealPlan = new MealPlan
            {
                MealPlanId = existing.Value.MealPlan.MealPlanId,
                UserId = request.UserId,
                Name = request.Name.Trim(),
                CalorieTarget = request.CalorieTarget,
                ProteinTarget = request.ProteinTarget,
                CarbohydrateTarget = request.CarbohydrateTarget,
                FatTarget = request.FatTarget,
                WaterTarget = request.WaterTarget
            };

            var meals = request.ToMeals();

            var updated = await _mealPlanRepository.UpdateAsync(mealPlan, meals, cancellationToken);

            if (updated is null)
            {
                throw new NotFoundException(nameof(MealPlan), request.UserId);
            }

            var foods = await _foodRepository.GetByIdsAsync(request.FoodIds(), cancellationToken);

            return updated.ToDto(meals, foods);
        }
    }
}
