using TaFortin.Domain.Entities;
using TaFortin.Domain.ValueObjects;

namespace TaFortin.UnitTests.Domain
{
    public class FoodTests
    {
        private static readonly Food PeitoDeFrango = new()
        {
            FoodId = 18,
            Name = "Peito de frango grelhado",
            Calories = 159m,
            Protein = 32m,
            Carbohydrates = 0m,
            Fat = 2.5m
        };

        [Fact]
        public void NutrientsFor_Porcao_CalculaProporcionalAos100g()
        {
            var nutrients = PeitoDeFrango.NutrientsFor(150m);

            Assert.Equal(new Nutrients(238.5m, 48m, 0m, 3.75m), nutrients);
        }

        [Fact]
        public void Sum_VariasPorcoes_SomaCadaNutriente()
        {
            var total = Nutrients.Sum(new[]
            {
                new Nutrients(100m, 10m, 5m, 1m),
                new Nutrients(50m, 2m, 8m, 0.5m)
            });

            Assert.Equal(new Nutrients(150m, 12m, 13m, 1.5m), total);
            Assert.Equal(Nutrients.Zero, Nutrients.Sum(Array.Empty<Nutrients>()));
        }

        [Theory]
        [InlineData(null, true, 7, true)]
        [InlineData(7, true, 7, true)]
        [InlineData(7, true, 8, false)]
        [InlineData(null, false, 7, false)]
        public void IsAvailableTo_DonoEStatus_DefineVisibilidade(int? ownerId, bool active, int userId, bool expected)
        {
            var food = new Food { UserId = ownerId, Active = active };

            Assert.Equal(expected, food.IsAvailableTo(userId));
        }
    }
}
