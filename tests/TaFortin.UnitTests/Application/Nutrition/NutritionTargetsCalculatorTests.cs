using TaFortin.Application.Nutrition.Services;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests.Application.Nutrition
{
    public class NutritionTargetsCalculatorTests
    {
        private static readonly DateOnly Today = new(2026, 11, 30);

        [Fact]
        public void Suggest_HomemGanhandoMassa_CalculaMetasPorMifflinStJeor()
        {
            // TMB = 10*80 + 6,25*178 - 5*31 + 5 = 1762,5; x1,55 (moderado) x1,1 (ganho) = 3005 -> 3010.
            var targets = NutritionTargetsCalculator.Suggest(TestData.Profile(), Today);

            Assert.Equal(3010, targets.CalorieTarget);
            Assert.Equal(160, targets.ProteinTarget);
            Assert.Equal(84, targets.FatTarget);
            Assert.Equal(404, targets.CarbohydrateTarget);
            Assert.Equal(2800, targets.WaterTarget);
        }

        [Fact]
        public void Suggest_DeficitAbaixoDoBasal_NaoPassaDoGastoBasal()
        {
            var profile = TestData.Profile(Gender.Female, Goal.LoseWeight);
            profile.ActivityLevel = ActivityLevel.Sedentary;
            profile.CurrentWeight = 45;
            profile.Height = 150;

            // TMB = 450 + 937,5 - 155 - 161 = 1071,5; x1,2 x0,8 = 1028,6 < TMB -> usa o basal.
            var targets = NutritionTargetsCalculator.Suggest(profile, Today);

            Assert.Equal(1070, targets.CalorieTarget);
        }

        [Theory]
        [InlineData("1995-04-12", "2026-04-11", 30)]
        [InlineData("1995-04-12", "2026-04-12", 31)]
        [InlineData("2000-02-29", "2026-02-27", 25)]
        [InlineData("2000-02-29", "2026-02-28", 26)]
        public void AgeAt_DataDoAniversario_ContaSoAnosCompletos(string birthDate, string today, int expected)
        {
            Assert.Equal(expected, NutritionTargetsCalculator.AgeAt(DateOnly.Parse(birthDate), DateOnly.Parse(today)));
        }

        [Fact]
        public void Resolve_PlanoSemMetaDeAgua_UsaMetasDoPlanoEAguaDoPerfil()
        {
            var plan = new MealPlan { CalorieTarget = 2500, ProteinTarget = 150, CarbohydrateTarget = 300, FatTarget = 70 };

            var targets = NutritionTargetsCalculator.Resolve(plan, TestData.Profile(), Today);

            Assert.NotNull(targets);
            Assert.Equal(2500, targets.CalorieTarget);
            Assert.Equal(2800, targets.WaterTarget);
        }

        [Fact]
        public void Resolve_SemPlanoNemPerfil_RetornaNulo()
        {
            Assert.Null(NutritionTargetsCalculator.Resolve(null, null, Today));
        }

        [Theory]
        [InlineData(80, 2800)]
        [InlineData(63, 2200)]
        [InlineData(64, 2250)]
        public void SuggestWater_Peso_Usa35MlPorQuiloArredondado(int weight, int expected)
        {
            Assert.Equal(expected, NutritionTargetsCalculator.SuggestWater(weight));
        }
    }
}
