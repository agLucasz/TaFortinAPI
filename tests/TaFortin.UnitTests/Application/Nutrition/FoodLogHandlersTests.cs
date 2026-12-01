using NSubstitute;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands.CopyFoodLogs;
using TaFortin.Application.Nutrition.Commands.UpdateFoodLog;
using TaFortin.Application.Nutrition.Queries.GetDailyNutritionSummary;
using TaFortin.Application.Nutrition.Queries.GetNutritionHistory;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests.Application.Nutrition
{
    public class FoodLogHandlersTests
    {
        private static readonly DateOnly Today = new(2026, 11, 30);
        private static readonly DateOnly Yesterday = Today.AddDays(-1);

        private readonly IMealPlanRepository _mealPlanRepository = Substitute.For<IMealPlanRepository>();
        private readonly IFoodLogRepository _foodLogRepository = Substitute.For<IFoodLogRepository>();
        private readonly IWaterLogRepository _waterLogRepository = Substitute.For<IWaterLogRepository>();
        private readonly IFoodRepository _foodRepository = Substitute.For<IFoodRepository>();
        private readonly IUserProfileRepository _userProfileRepository = Substitute.For<IUserProfileRepository>();

        public FoodLogHandlersTests()
        {
            var excluido = TestData.Food(91, "Alimento excluído", 100m, 1m, 1m, 1m, userId: TestData.UserId, active: false);
            var catalog = TestData.Catalog(TestData.Arroz, TestData.PaoFrances, TestData.Frango, TestData.Ovo, excluido);

            _foodRepository
                .GetByIdsAsync(Arg.Any<IEnumerable<int>>(), Arg.Any<CancellationToken>())
                .Returns(call => (IReadOnlyDictionary<int, Food>)call.Arg<IEnumerable<int>>()
                    .Where(catalog.ContainsKey)
                    .ToDictionary(id => id, id => catalog[id]));

            _waterLogRepository
                .GetByUserAndDateAsync(Arg.Any<int>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
                .Returns(Array.Empty<WaterLog>());
        }

        private static FoodLog Log(int id, int foodId, MealType mealType, decimal quantity, DateOnly date, int userId = TestData.UserId) => new()
        {
            FoodLogId = id,
            UserId = userId,
            FoodId = foodId,
            MealType = mealType,
            Quantity = quantity,
            Date = date
        };

        [Fact]
        public async Task DailySummary_PlanoERegistros_AgrupaPorRefeicaoNaOrdemDoDia()
        {
            var plan = new MealPlan { MealPlanId = 3, CalorieTarget = 2500, ProteinTarget = 150, CarbohydrateTarget = 300, FatTarget = 70 };
            var lunch = (new Meal { MealType = MealType.Lunch, Time = new TimeOnly(12, 30) },
                (IReadOnlyList<MealItem>)new[] { new MealItem { FoodId = 1, Quantity = 200 } });

            _mealPlanRepository
                .GetActiveByUserAsync(TestData.UserId, Arg.Any<CancellationToken>())
                .Returns((plan, (IReadOnlyList<(Meal, IReadOnlyList<MealItem>)>)new[] { lunch }));
            _userProfileRepository.GetByUserIdAsync(TestData.UserId, Arg.Any<CancellationToken>()).Returns(TestData.Profile());
            _foodLogRepository
                .GetByUserAndDateAsync(TestData.UserId, Today, Arg.Any<CancellationToken>())
                .Returns(new[] { Log(1, 8, MealType.Breakfast, 50, Today), Log(2, 26, MealType.Breakfast, 100, Today) });
            _waterLogRepository
                .GetByUserAndDateAsync(TestData.UserId, Today, Arg.Any<CancellationToken>())
                .Returns(new[] { new WaterLog { Amount = 300, Date = Today }, new WaterLog { Amount = 500, Date = Today } });

            var handler = new GetDailyNutritionSummaryQueryHandler(
                _mealPlanRepository, _foodLogRepository, _waterLogRepository, _foodRepository, _userProfileRepository);

            var summary = await handler.Handle(new GetDailyNutritionSummaryQuery { UserId = TestData.UserId, Date = Today }, default);

            Assert.Equal(3, summary.MealPlanId);
            Assert.Equal(new[] { MealType.Breakfast, MealType.Lunch }, summary.Meals.Select(meal => meal.MealType));
            Assert.Equal(296m, summary.Consumed.Calories);
            Assert.Equal(296m, summary.Meals[0].ConsumedNutrients.Calories);
            Assert.Empty(summary.Meals[0].PlannedItems);
            Assert.Equal(256m, summary.Meals[1].PlannedNutrients.Calories);
            Assert.Equal(new TimeOnly(12, 30), summary.Meals[1].Time);
            Assert.Equal(800, summary.Water.Consumed);
            Assert.Equal(2800, summary.Water.Target);
        }

        [Fact]
        public async Task CopyFoodLogs_SoUmaRefeicao_CopiaSoElaParaODiaNovo()
        {
            _foodLogRepository
                .GetByUserAndDateAsync(TestData.UserId, Yesterday, Arg.Any<CancellationToken>())
                .Returns(new[]
                {
                    Log(1, 8, MealType.Breakfast, 50, Yesterday),
                    Log(2, 1, MealType.Lunch, 200, Yesterday),
                    Log(3, 18, MealType.Lunch, 150, Yesterday),
                    Log(4, 91, MealType.Lunch, 100, Yesterday)
                });

            var handler = new CopyFoodLogsCommandHandler(_foodLogRepository, _foodRepository);

            var copies = (await handler.Handle(new CopyFoodLogsCommand
            {
                UserId = TestData.UserId,
                FromDate = Yesterday,
                ToDate = Today,
                MealType = MealType.Lunch
            }, default)).ToList();

            // O alimento excluído (91) fica de fora.
            Assert.Equal(new[] { 1, 18 }, copies.Select(log => log.FoodId));
            Assert.All(copies, log => Assert.Equal(Today, log.Date));
            await _foodLogRepository.Received(1).AddRangeAsync(
                Arg.Is<IReadOnlyList<FoodLog>>(logs => logs.Count == 2 && logs.All(log => log.Date == Today)),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CopyFoodLogs_DiaSemRegistros_NaoGravaNada()
        {
            _foodLogRepository
                .GetByUserAndDateAsync(TestData.UserId, Yesterday, Arg.Any<CancellationToken>())
                .Returns(Array.Empty<FoodLog>());

            var handler = new CopyFoodLogsCommandHandler(_foodLogRepository, _foodRepository);

            var copies = await handler.Handle(new CopyFoodLogsCommand { UserId = TestData.UserId, FromDate = Yesterday, ToDate = Today }, default);

            Assert.Empty(copies);
            await _foodLogRepository.DidNotReceive().AddRangeAsync(Arg.Any<IReadOnlyList<FoodLog>>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateFoodLog_RegistroDeOutroUsuario_LancaNotFound()
        {
            _foodLogRepository.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(Log(5, 1, MealType.Lunch, 100, Today, userId: 2));

            var handler = new UpdateFoodLogCommandHandler(_foodLogRepository, _foodRepository);

            await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
                new UpdateFoodLogCommand { FoodLogId = 5, UserId = TestData.UserId, Quantity = 150, MealType = MealType.Dinner },
                default));

            await _foodLogRepository.DidNotReceive().UpdateAsync(Arg.Any<FoodLog>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateFoodLog_RegistroDoUsuario_AtualizaQuantidadeERefeicao()
        {
            _foodLogRepository.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(Log(5, 1, MealType.Lunch, 100, Today));
            _foodLogRepository.UpdateAsync(Arg.Any<FoodLog>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<FoodLog>());

            var handler = new UpdateFoodLogCommandHandler(_foodLogRepository, _foodRepository);

            var updated = await handler.Handle(
                new UpdateFoodLogCommand { FoodLogId = 5, UserId = TestData.UserId, Quantity = 150, MealType = MealType.Dinner },
                default);

            Assert.Equal(MealType.Dinner, updated.MealType);
            Assert.Equal(150m, updated.Quantity);
            Assert.Equal(192m, updated.Nutrients.Calories);
        }

        [Fact]
        public async Task History_SemanaComDoisDiasRegistrados_CalculaMediaSoDosDiasRegistrados()
        {
            var from = Today.AddDays(-6);
            _userProfileRepository.GetByUserIdAsync(TestData.UserId, Arg.Any<CancellationToken>()).Returns(TestData.Profile());
            _foodLogRepository
                .GetByUserAndPeriodAsync(TestData.UserId, from, Today, Arg.Any<CancellationToken>())
                .Returns(new[]
                {
                    // 3000 kcal: dentro da meta (3010 ± 10%).
                    Log(1, 1, MealType.Lunch, 2343.75m, Yesterday),
                    // 1000 kcal: fora da meta.
                    Log(2, 8, MealType.Breakfast, 333.333m, Today)
                });
            _waterLogRepository
                .GetByUserAndPeriodAsync(TestData.UserId, from, Today, Arg.Any<CancellationToken>())
                .Returns(new[] { new WaterLog { Amount = 2000, Date = Today } });

            var handler = new GetNutritionHistoryQueryHandler(
                _mealPlanRepository, _foodLogRepository, _waterLogRepository, _foodRepository, _userProfileRepository);

            var history = await handler.Handle(new GetNutritionHistoryQuery { UserId = TestData.UserId, From = from, To = Today }, default);

            Assert.Equal(7, history.Days.Count);
            Assert.Equal(2, history.LoggedDays);
            Assert.Equal(1, history.DaysWithinCalorieTarget);
            Assert.Equal(2000m, history.Average.Calories);
            Assert.Equal(2000, history.AverageWater);
            Assert.Equal(0, history.Days[0].LogCount);
            Assert.Equal(2000, history.Days[^1].Water);
        }
    }
}
