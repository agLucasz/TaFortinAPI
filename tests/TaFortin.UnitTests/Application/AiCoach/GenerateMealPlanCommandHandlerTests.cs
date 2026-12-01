using NSubstitute;
using TaFortin.Application.AiCoach.Commands.GenerateMealPlan;
using TaFortin.Application.AiCoach.DTOs;
using TaFortin.Application.AiCoach.Interfaces;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests.Application.AiCoach
{
    public class GenerateMealPlanCommandHandlerTests
    {
        private readonly IMealPlanGenerator _generator = Substitute.For<IMealPlanGenerator>();
        private readonly IFoodRepository _foodRepository = Substitute.For<IFoodRepository>();
        private readonly IMealPlanRepository _mealPlanRepository = Substitute.For<IMealPlanRepository>();
        private readonly IUserProfileRepository _userProfileRepository = Substitute.For<IUserProfileRepository>();

        public GenerateMealPlanCommandHandlerTests()
        {
            _foodRepository
                .SearchAsync(TestData.UserId, null, false, GenerateMealPlanCommandHandler.MaximumCatalogSize, Arg.Any<CancellationToken>())
                .Returns(new[] { TestData.Arroz, TestData.PaoFrances, TestData.Frango, TestData.Ovo });
            _foodRepository
                .GetServingsAsync(Arg.Any<IEnumerable<int>>(), Arg.Any<CancellationToken>())
                .Returns(new Dictionary<int, IReadOnlyList<FoodServing>>
                {
                    [8] = new[] { new FoodServing { FoodId = 8, Description = "1 unidade", Quantity = 50 } }
                });
        }

        private GenerateMealPlanCommandHandler CreateHandler() =>
            new(_generator, _foodRepository, _mealPlanRepository, _userProfileRepository);

        [Fact]
        public async Task Handle_RespostaDaIa_DescartaAlimentosForaDoCatalogoERefeicoesNaoPedidas()
        {
            _userProfileRepository.GetByUserIdAsync(TestData.UserId, Arg.Any<CancellationToken>()).Returns(TestData.Profile());
            _generator.GenerateAsync(Arg.Any<MealPlanGenerationRequest>(), Arg.Any<CancellationToken>()).Returns(new GeneratedMealPlan
            {
                Name = "Plano de ganho",
                Meals =
                {
                    new GeneratedMeal
                    {
                        MealType = MealType.Lunch,
                        Time = new TimeOnly(12, 30),
                        Items =
                        {
                            new GeneratedMealItem { FoodId = 1, Quantity = 151 },
                            new GeneratedMealItem { FoodId = 1, Quantity = 50 },
                            new GeneratedMealItem { FoodId = 999, Quantity = 100 },
                            new GeneratedMealItem { FoodId = 18, Quantity = 2 }
                        }
                    },
                    new GeneratedMeal { MealType = MealType.Lunch, Items = { new GeneratedMealItem { FoodId = 26, Quantity = 100 } } },
                    new GeneratedMeal { MealType = MealType.Supper, Items = { new GeneratedMealItem { FoodId = 26, Quantity = 100 } } },
                    new GeneratedMeal { MealType = MealType.Breakfast, Items = { new GeneratedMealItem { FoodId = 8, Quantity = 50 } } }
                }
            });

            var plan = await CreateHandler().Handle(new GenerateMealPlanCommand
            {
                UserId = TestData.UserId,
                MealTypes = { MealType.Lunch, MealType.Breakfast }
            }, default);

            Assert.Equal(0, plan.MealPlanId);
            Assert.Equal("Plano de ganho", plan.Name);
            Assert.Equal(3010, plan.CalorieTarget);
            Assert.Equal(new[] { MealType.Breakfast, MealType.Lunch }, plan.Meals.Select(meal => meal.MealType));

            // Arroz repetido somado (151 + 50 = 201 -> 200 g); id desconhecido e porção de 2 g descartados.
            var lunch = plan.Meals[1];
            var item = Assert.Single(lunch.Items);
            Assert.Equal(1, item.FoodId);
            Assert.Equal(200m, item.Quantity);
            Assert.Equal(new TimeOnly(12, 30), lunch.Time);
        }

        [Fact]
        public async Task Handle_MetasDoComando_EnviaParaAIaComCatalogoEMedidas()
        {
            MealPlanGenerationRequest? sent = null;
            _generator
                .GenerateAsync(Arg.Do<MealPlanGenerationRequest>(request => sent = request), Arg.Any<CancellationToken>())
                .Returns(new GeneratedMealPlan
                {
                    Meals = { new GeneratedMeal { MealType = MealType.Breakfast, Items = { new GeneratedMealItem { FoodId = 8, Quantity = 50 } } } }
                });

            var plan = await CreateHandler().Handle(new GenerateMealPlanCommand
            {
                UserId = TestData.UserId,
                CalorieTarget = 2200,
                ProteinTarget = 140,
                CarbohydrateTarget = 250,
                FatTarget = 60,
                Preferences = "  sem lactose "
            }, default);

            Assert.NotNull(sent);
            Assert.Equal(2200, sent.CalorieTarget);
            Assert.Equal("sem lactose", sent.Preferences);
            Assert.Equal(GenerateMealPlanCommand.DefaultMealTypes, sent.MealTypes);
            Assert.Equal("1 unidade = 50 g", sent.Foods.Single(food => food.FoodId == 8).Servings);
            Assert.Equal("Plano sugerido pela IA", plan.Name);
        }

        [Fact]
        public async Task Handle_SemMetasNemPerfil_LancaValidationException()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                CreateHandler().Handle(new GenerateMealPlanCommand { UserId = TestData.UserId }, default));

            await _generator.DidNotReceive().GenerateAsync(Arg.Any<MealPlanGenerationRequest>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_IaSemNenhumaRefeicaoValida_LancaExternalServiceException()
        {
            _userProfileRepository.GetByUserIdAsync(TestData.UserId, Arg.Any<CancellationToken>()).Returns(TestData.Profile());
            _generator.GenerateAsync(Arg.Any<MealPlanGenerationRequest>(), Arg.Any<CancellationToken>()).Returns(new GeneratedMealPlan
            {
                Meals = { new GeneratedMeal { MealType = MealType.Lunch, Items = { new GeneratedMealItem { FoodId = 999, Quantity = 100 } } } }
            });

            await Assert.ThrowsAsync<ExternalServiceException>(() =>
                CreateHandler().Handle(new GenerateMealPlanCommand { UserId = TestData.UserId }, default));
        }
    }
}
