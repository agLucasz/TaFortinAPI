using NSubstitute;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Common.Models;
using TaFortin.Application.Nutrition.Commands.CreateFood;
using TaFortin.Application.Nutrition.Commands.ImportExternalFood;
using TaFortin.Application.Nutrition.Commands.UpdateFood;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests.Application.Nutrition
{
    public class FoodHandlersTests
    {
        private readonly IFoodRepository _foodRepository = Substitute.For<IFoodRepository>();
        private readonly IOpenFoodFactsService _openFoodFactsService = Substitute.For<IOpenFoodFactsService>();

        [Fact]
        public async Task UpdateFood_AlimentoDoCatalogo_LancaNotFound()
        {
            _foodRepository
                .GetByIdsAsync(Arg.Any<IEnumerable<int>>(), Arg.Any<CancellationToken>())
                .Returns(TestData.Catalog(TestData.Arroz));

            var handler = new UpdateFoodCommandHandler(_foodRepository);

            await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
                new UpdateFoodCommand { FoodId = 1, UserId = TestData.UserId, Name = "Arroz" },
                default));
        }

        [Fact]
        public async Task CreateFood_ComandoValido_SalvaComoAlimentoDoUsuario()
        {
            var userRepository = Substitute.For<IUserRepository>();
            userRepository.GetByIdAsync(TestData.UserId, Arg.Any<CancellationToken>()).Returns(new User { UserId = TestData.UserId });

            var handler = new CreateFoodCommandHandler(_foodRepository, userRepository);

            var food = await handler.Handle(new CreateFoodCommand
            {
                UserId = TestData.UserId,
                Name = "  Pão de fermentação natural ",
                Calories = 260,
                Protein = 9,
                Carbohydrates = 50,
                Fat = 2,
                Servings = { new FoodServingItemCommand { Description = "1 fatia", Quantity = 40 } }
            }, default);

            Assert.True(food.IsCustom);
            Assert.Equal(FoodSource.User, food.Source);
            Assert.Equal("Pão de fermentação natural", food.Name);
            Assert.Equal("1 fatia", Assert.Single(food.Servings).Description);
            await _foodRepository.Received(1).AddAsync(
                Arg.Is<Food>(saved => saved.UserId == TestData.UserId && saved.SearchName == "PAO DE FERMENTACAO NATURAL"),
                Arg.Any<IReadOnlyList<FoodServing>>(),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ImportExternalFood_ProdutoJaImportado_DevolveOExistenteSemConsultarAApi()
        {
            var existing = TestData.Food(70, "Iogurte Grego (Vigor)", 120m, 6m, 12m, 5m);
            existing.Source = FoodSource.OpenFoodFacts;
            existing.ExternalId = "7891999009739";

            _foodRepository.GetByExternalIdAsync(FoodSource.OpenFoodFacts, "7891999009739", Arg.Any<CancellationToken>()).Returns(existing);
            _foodRepository
                .GetServingsAsync(Arg.Any<IEnumerable<int>>(), Arg.Any<CancellationToken>())
                .Returns(new Dictionary<int, IReadOnlyList<FoodServing>>());

            var handler = new ImportExternalFoodCommandHandler(_foodRepository, _openFoodFactsService);

            var food = await handler.Handle(new ImportExternalFoodCommand { UserId = TestData.UserId, Barcode = "7891999009739" }, default);

            Assert.Equal(70, food.FoodId);
            await _openFoodFactsService.DidNotReceive().GetByBarcodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ImportExternalFood_ProdutoNovo_SalvaComMarcaNoNomeEPorcaoDoRotulo()
        {
            _openFoodFactsService.GetByBarcodeAsync("7891000100103", Arg.Any<CancellationToken>()).Returns(new OpenFoodFactsProduct
            {
                Code = "7891000100103",
                Name = "Leite condensado",
                Brand = "Nestlé",
                Calories = 325,
                Protein = 7,
                Carbohydrates = 55,
                Fat = 8,
                ServingQuantity = 20
            });

            var handler = new ImportExternalFoodCommandHandler(_foodRepository, _openFoodFactsService);

            var food = await handler.Handle(new ImportExternalFoodCommand { UserId = TestData.UserId, Barcode = "7891000100103" }, default);

            Assert.Equal("Leite condensado (Nestlé)", food.Name);
            Assert.Equal(FoodSource.OpenFoodFacts, food.Source);
            Assert.False(food.IsCustom);
            var serving = Assert.Single(food.Servings);
            Assert.Equal("1 porção", serving.Description);
            Assert.Equal(20m, serving.Quantity);
        }

        [Fact]
        public async Task ImportExternalFood_ProdutoSemTabela_LancaNotFound()
        {
            _openFoodFactsService.GetByBarcodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((OpenFoodFactsProduct?)null);

            var handler = new ImportExternalFoodCommandHandler(_foodRepository, _openFoodFactsService);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.Handle(new ImportExternalFoodCommand { UserId = TestData.UserId, Barcode = "123456789" }, default));
        }
    }
}
