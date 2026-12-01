using NSubstitute;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands.CreateFood;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;
using TaFortin.Application.Nutrition.Commands.LogFoodConsumption;
using TaFortin.Application.Nutrition.Queries.GetNutritionHistory;
using TaFortin.Application.Nutrition.Validators;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests.Application.Nutrition
{
    public class NutritionValidatorsTests
    {
        private readonly IFoodRepository _foodRepository = Substitute.For<IFoodRepository>();
        private readonly IMealPlanRepository _mealPlanRepository = Substitute.For<IMealPlanRepository>();

        public NutritionValidatorsTests()
        {
            var alimentoDeOutroUsuario = TestData.Food(90, "Bolo da vó", 350m, 5m, 50m, 14m, userId: 2);
            var catalog = TestData.Catalog(TestData.Arroz, TestData.Frango, alimentoDeOutroUsuario);

            _foodRepository
                .GetByIdsAsync(Arg.Any<IEnumerable<int>>(), Arg.Any<CancellationToken>())
                .Returns(call => (IReadOnlyDictionary<int, Food>)call.Arg<IEnumerable<int>>()
                    .Where(catalog.ContainsKey)
                    .ToDictionary(id => id, id => catalog[id]));
        }

        private static CreateMealPlanCommand ValidPlan() => new()
        {
            UserId = TestData.UserId,
            Name = "Dieta",
            CalorieTarget = 2500,
            ProteinTarget = 150,
            CarbohydrateTarget = 300,
            FatTarget = 70,
            Meals =
            {
                new CreateMealPlanMealItemCommand
                {
                    MealType = MealType.Lunch,
                    Items = { new CreateMealPlanFoodItemCommand { FoodId = 1, Quantity = 200 } }
                }
            }
        };

        [Fact]
        public async Task CreateMealPlan_PlanoValido_NaoTemErros()
        {
            var result = await new CreateMealPlanCommandValidator(_foodRepository, _mealPlanRepository).ValidateAsync(ValidPlan());

            Assert.True(result.IsValid, string.Join("; ", result.Errors));
        }

        [Fact]
        public async Task CreateMealPlan_RefeicaoRepetida_RetornaErroEmMeals()
        {
            var command = ValidPlan();
            command.Meals.Add(new CreateMealPlanMealItemCommand
            {
                MealType = MealType.Lunch,
                Items = { new CreateMealPlanFoodItemCommand { FoodId = 18, Quantity = 100 } }
            });

            var result = await new CreateMealPlanCommandValidator(_foodRepository, _mealPlanRepository).ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "Meals");
        }

        [Fact]
        public async Task CreateMealPlan_AlimentoDeOutroUsuario_RetornaErroEmMeals()
        {
            var command = ValidPlan();
            command.Meals[0].Items.Add(new CreateMealPlanFoodItemCommand { FoodId = 90, Quantity = 50 });

            var result = await new CreateMealPlanCommandValidator(_foodRepository, _mealPlanRepository).ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "Meals" && error.ErrorMessage.Contains("não existem"));
        }

        [Fact]
        public async Task CreateMealPlan_UsuarioJaTemPlano_RetornaErroEmUserId()
        {
            _mealPlanRepository
                .GetActiveByUserAsync(TestData.UserId, Arg.Any<CancellationToken>())
                .Returns((new MealPlan(), (IReadOnlyList<(Meal, IReadOnlyList<MealItem>)>)Array.Empty<(Meal, IReadOnlyList<MealItem>)>()));

            var result = await new CreateMealPlanCommandValidator(_foodRepository, _mealPlanRepository).ValidateAsync(ValidPlan());

            Assert.Contains(result.Errors, error => error.PropertyName == "UserId");
        }

        [Fact]
        public async Task CreateMealPlan_MetaDeAguaForaDaFaixa_RetornaErroEmWaterTarget()
        {
            var command = ValidPlan();
            command.WaterTarget = 100;

            var result = await new CreateMealPlanCommandValidator(_foodRepository, _mealPlanRepository).ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "WaterTarget");
        }

        [Fact]
        public async Task LogFoodConsumption_DataFutura_RetornaErroEmDate()
        {
            var command = new LogFoodConsumptionCommand
            {
                UserId = TestData.UserId,
                Date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5),
                MealType = MealType.Lunch,
                Items = { new LogFoodItemCommand { FoodId = 1, Quantity = 100 } }
            };

            var result = await new LogFoodConsumptionCommandValidator(_foodRepository).ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "Date");
        }

        [Fact]
        public async Task CreateFood_MacrosPassamDe100g_RetornaErro()
        {
            var command = new CreateFoodCommand
            {
                UserId = TestData.UserId,
                Name = "Pasta proteica",
                Calories = 500,
                Protein = 60,
                Carbohydrates = 30,
                Fat = 20,
                Servings = { new FoodServingItemCommand { Description = "1 colher", Quantity = 15 } }
            };

            var result = await new CreateFoodCommandValidator().ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "Nutrients");
        }

        [Fact]
        public async Task CreateFood_MedidaSemDescricao_RetornaErroNaMedida()
        {
            var command = new CreateFoodCommand
            {
                UserId = TestData.UserId,
                Name = "Pão de fermentação natural",
                Calories = 260,
                Protein = 9,
                Carbohydrates = 50,
                Fat = 2,
                Servings = { new FoodServingItemCommand { Description = " ", Quantity = 40 } }
            };

            var result = await new CreateFoodCommandValidator().ValidateAsync(command);

            Assert.Contains(result.Errors, error => error.PropertyName == "Servings[0].Description");
        }

        [Fact]
        public async Task GetNutritionHistory_PeriodoMaiorQue92Dias_RetornaErro()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var query = new GetNutritionHistoryQuery { UserId = TestData.UserId, From = today.AddDays(-100), To = today };

            var result = await new GetNutritionHistoryQueryValidator().ValidateAsync(query);

            Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("92 dias"));
        }
    }
}
