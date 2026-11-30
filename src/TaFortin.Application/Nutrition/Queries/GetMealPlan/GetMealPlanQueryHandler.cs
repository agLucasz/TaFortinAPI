using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Queries.GetMealPlan
{
    public class GetMealPlanQueryHandler : IRequestHandler<GetMealPlanQuery, MealPlanDto>
    {
        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IFoodRepository _foodRepository;

        public GetMealPlanQueryHandler(IMealPlanRepository mealPlanRepository, IFoodRepository foodRepository)
        {
            _mealPlanRepository = mealPlanRepository;
            _foodRepository = foodRepository;
        }

        public async Task<MealPlanDto> Handle(GetMealPlanQuery request, CancellationToken cancellationToken)
        {
            var result = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);

            if (result is null)
            {
                throw new NotFoundException(nameof(MealPlan), request.UserId);
            }

            var (mealPlan, meals) = result.Value;

            var foods = await _foodRepository.GetByIdsAsync(
                meals.SelectMany(item => item.Items).Select(item => item.FoodId).Distinct(),
                cancellationToken);

            return mealPlan.ToDto(meals, foods);
        }
    }
}
