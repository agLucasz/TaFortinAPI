using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Application.Nutrition.Services;
using TaFortin.Domain.Entities;
using TaFortin.Domain.ValueObjects;

namespace TaFortin.Application.Nutrition.Queries.GetDailyNutritionSummary
{
    public class GetDailyNutritionSummaryQueryHandler : IRequestHandler<GetDailyNutritionSummaryQuery, DailyNutritionSummaryDto>
    {
        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IFoodLogRepository _foodLogRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IUserProfileRepository _userProfileRepository;

        public GetDailyNutritionSummaryQueryHandler(
            IMealPlanRepository mealPlanRepository,
            IFoodLogRepository foodLogRepository,
            IFoodRepository foodRepository,
            IUserProfileRepository userProfileRepository)
        {
            _mealPlanRepository = mealPlanRepository;
            _foodLogRepository = foodLogRepository;
            _foodRepository = foodRepository;
            _userProfileRepository = userProfileRepository;
        }

        public async Task<DailyNutritionSummaryDto> Handle(GetDailyNutritionSummaryQuery request, CancellationToken cancellationToken)
        {
            var plan = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);
            var logs = await _foodLogRepository.GetByUserAndDateAsync(request.UserId, request.Date, cancellationToken);

            var plannedMeals = plan?.Meals ?? Array.Empty<(Meal Meal, IReadOnlyList<MealItem> Items)>();

            var foodIds = plannedMeals
                .SelectMany(item => item.Items)
                .Select(item => item.FoodId)
                .Concat(logs.Select(log => log.FoodId))
                .Distinct();

            var foods = await _foodRepository.GetByIdsAsync(foodIds, cancellationToken);

            var mealTypes = plannedMeals
                .Select(item => item.Meal.MealType)
                .Concat(logs.Select(log => log.MealType))
                .Distinct()
                .OrderBy(mealType => mealType);

            var meals = mealTypes.Select(mealType =>
            {
                var planned = plannedMeals.Where(item => item.Meal.MealType == mealType).ToList();
                var plannedItems = planned.SelectMany(item => item.Items).ToList();
                var mealLogs = logs.Where(log => log.MealType == mealType).ToList();

                return new DailyMealDto
                {
                    MealType = mealType,
                    Time = planned.Select(item => item.Meal.Time).FirstOrDefault(),
                    PlannedItems = plannedItems.Select(item => item.ToDto(foods)).ToList(),
                    PlannedNutrients = Nutrients.Sum(plannedItems.Select(item => NutritionMappings.NutrientsOf(item, foods))).ToDto(),
                    Logs = mealLogs.Select(log => log.ToDto(foods)).ToList(),
                    ConsumedNutrients = Nutrients.Sum(mealLogs.Select(log => NutritionMappings.NutrientsOf(log, foods))).ToDto()
                };
            }).ToList();

            return new DailyNutritionSummaryDto
            {
                Date = request.Date,
                MealPlanId = plan?.MealPlan.MealPlanId,
                Targets = plan?.MealPlan.ToTargetsDto() ?? await SuggestTargetsAsync(request, cancellationToken),
                Consumed = Nutrients.Sum(logs.Select(log => NutritionMappings.NutrientsOf(log, foods))).ToDto(),
                Meals = meals
            };
        }

        private async Task<NutritionTargetsDto?> SuggestTargetsAsync(GetDailyNutritionSummaryQuery request, CancellationToken cancellationToken)
        {
            var userProfile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            return userProfile is null ? null : NutritionTargetsCalculator.Suggest(userProfile, request.Date);
        }
    }
}
