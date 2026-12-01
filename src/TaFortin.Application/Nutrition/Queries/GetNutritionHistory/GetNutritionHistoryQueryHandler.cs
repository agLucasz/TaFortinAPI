using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Application.Nutrition.Services;
using TaFortin.Domain.ValueObjects;

namespace TaFortin.Application.Nutrition.Queries.GetNutritionHistory
{
    public class GetNutritionHistoryQueryHandler : IRequestHandler<GetNutritionHistoryQuery, NutritionHistoryDto>
    {
        /// <summary>Faixa em torno da meta de calorias que conta como "dentro da meta".</summary>
        private const decimal CalorieTolerance = 0.10m;

        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IFoodLogRepository _foodLogRepository;
        private readonly IWaterLogRepository _waterLogRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IUserProfileRepository _userProfileRepository;

        public GetNutritionHistoryQueryHandler(
            IMealPlanRepository mealPlanRepository,
            IFoodLogRepository foodLogRepository,
            IWaterLogRepository waterLogRepository,
            IFoodRepository foodRepository,
            IUserProfileRepository userProfileRepository)
        {
            _mealPlanRepository = mealPlanRepository;
            _foodLogRepository = foodLogRepository;
            _waterLogRepository = waterLogRepository;
            _foodRepository = foodRepository;
            _userProfileRepository = userProfileRepository;
        }

        public async Task<NutritionHistoryDto> Handle(GetNutritionHistoryQuery request, CancellationToken cancellationToken)
        {
            var plan = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);
            var profile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            var logs = await _foodLogRepository.GetByUserAndPeriodAsync(request.UserId, request.From, request.To, cancellationToken);
            var waterLogs = await _waterLogRepository.GetByUserAndPeriodAsync(request.UserId, request.From, request.To, cancellationToken);
            var foods = await _foodRepository.GetByIdsAsync(logs.Select(log => log.FoodId).Distinct(), cancellationToken);

            var logsByDate = logs.ToLookup(log => log.Date);
            var waterByDate = waterLogs.GroupBy(log => log.Date).ToDictionary(group => group.Key, group => group.Sum(log => log.Amount));

            var days = new List<(NutritionHistoryDayDto Day, Nutrients Consumed)>();
            for (var date = request.From; date <= request.To; date = date.AddDays(1))
            {
                var dayLogs = logsByDate[date].ToList();
                var consumed = Nutrients.Sum(dayLogs.Select(log => NutritionMappings.NutrientsOf(log, foods)));

                days.Add((new NutritionHistoryDayDto
                {
                    Date = date,
                    Consumed = consumed.ToDto(),
                    Water = waterByDate.TryGetValue(date, out var water) ? water : 0,
                    LogCount = dayLogs.Count
                }, consumed));
            }

            var targets = NutritionTargetsCalculator.Resolve(plan?.MealPlan, profile, request.To);
            var loggedDays = days.Where(item => item.Day.LogCount > 0).ToList();
            var waterDays = days.Where(item => item.Day.Water > 0).ToList();

            return new NutritionHistoryDto
            {
                From = request.From,
                To = request.To,
                Targets = targets,
                Days = days.Select(item => item.Day).ToList(),
                Average = Average(loggedDays.Select(item => item.Consumed).ToList()).ToDto(),
                AverageWater = waterDays.Count == 0 ? 0 : (int)Math.Round(waterDays.Average(item => item.Day.Water)),
                LoggedDays = loggedDays.Count,
                DaysWithinCalorieTarget = targets is null
                    ? 0
                    : loggedDays.Count(item => IsWithinTarget(item.Consumed.Calories, targets.CalorieTarget))
            };
        }

        private static Nutrients Average(IReadOnlyList<Nutrients> days)
        {
            if (days.Count == 0)
            {
                return Nutrients.Zero;
            }

            var total = Nutrients.Sum(days);
            return new Nutrients(
                total.Calories / days.Count,
                total.Protein / days.Count,
                total.Carbohydrates / days.Count,
                total.Fat / days.Count);
        }

        private static bool IsWithinTarget(decimal calories, int target) =>
            target > 0 && Math.Abs(calories - target) <= target * CalorieTolerance;
    }
}
