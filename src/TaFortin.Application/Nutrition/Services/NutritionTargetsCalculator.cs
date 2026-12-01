using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.Services
{
    /// <summary>
    /// Sugere metas diárias a partir do perfil: gasto basal pela fórmula de Mifflin-St Jeor,
    /// multiplicado pelo nível de atividade e ajustado pelo objetivo.
    /// </summary>
    public static class NutritionTargetsCalculator
    {
        private const decimal CaloriesPerGramOfProtein = 4m;
        private const decimal CaloriesPerGramOfCarbohydrate = 4m;
        private const decimal CaloriesPerGramOfFat = 9m;

        /// <summary>Parcela das calorias que vem de gordura.</summary>
        private const decimal FatShare = 0.25m;

        /// <summary>Água por dia: 35 ml por quilo, arredondado para 50 ml.</summary>
        public static int SuggestWater(int weightInKilograms) =>
            (int)(Math.Round(weightInKilograms * 35m / 50m, MidpointRounding.AwayFromZero) * 50m);

        /// <summary>
        /// Metas em vigor: as do plano (com a água sugerida pelo peso quando o plano não define) ou,
        /// sem plano, as sugeridas pelo perfil; <c>null</c> sem plano nem perfil.
        /// </summary>
        public static NutritionTargetsDto? Resolve(MealPlan? mealPlan, UserProfile? profile, DateOnly today)
        {
            if (mealPlan is null)
            {
                return profile is null ? null : Suggest(profile, today);
            }

            return new NutritionTargetsDto
            {
                CalorieTarget = mealPlan.CalorieTarget,
                ProteinTarget = mealPlan.ProteinTarget,
                CarbohydrateTarget = mealPlan.CarbohydrateTarget,
                FatTarget = mealPlan.FatTarget,
                WaterTarget = mealPlan.WaterTarget ?? (profile is null ? null : SuggestWater(profile.CurrentWeight))
            };
        }

        public static NutritionTargetsDto Suggest(UserProfile profile, DateOnly today)
        {
            var age = AgeAt(DateOnly.FromDateTime(profile.BirthDate), today);
            var weight = (decimal)profile.CurrentWeight;

            var basalMetabolicRate = 10m * weight + 6.25m * profile.Height - 5m * age + GenderOffset(profile.Gender);
            var maintenance = basalMetabolicRate * ActivityFactor(profile.ActivityLevel);

            // O déficit nunca deixa a meta abaixo do gasto basal.
            var calories = Math.Max(maintenance * GoalFactor(profile.Goal), basalMetabolicRate);
            var roundedCalories = (int)(Math.Round(calories / 10m, MidpointRounding.AwayFromZero) * 10m);

            var protein = Round(weight * ProteinPerKilogram(profile.Goal));
            var fat = Round(roundedCalories * FatShare / CaloriesPerGramOfFat);
            var remainingCalories = roundedCalories - protein * CaloriesPerGramOfProtein - fat * CaloriesPerGramOfFat;
            var carbohydrates = Math.Max(0, Round(remainingCalories / CaloriesPerGramOfCarbohydrate));

            return new NutritionTargetsDto
            {
                CalorieTarget = roundedCalories,
                ProteinTarget = protein,
                CarbohydrateTarget = carbohydrates,
                FatTarget = fat,
                WaterTarget = SuggestWater(profile.CurrentWeight)
            };
        }

        private static int Round(decimal value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

        /// <summary>Idade completa em <paramref name="today"/> (29/02 conta como 28/02 em anos não bissextos).</summary>
        public static int AgeAt(DateOnly birthDate, DateOnly today)
        {
            var age = today.Year - birthDate.Year;
            var birthdayThisYear = new DateOnly(
                today.Year,
                birthDate.Month,
                Math.Min(birthDate.Day, DateTime.DaysInMonth(today.Year, birthDate.Month)));

            return today < birthdayThisYear ? age - 1 : age;
        }

        // "Outro" usa a média entre as constantes masculina e feminina.
        private static decimal GenderOffset(Gender gender) => gender switch
        {
            Gender.Male => 5m,
            Gender.Female => -161m,
            _ => -78m
        };

        private static decimal ActivityFactor(ActivityLevel activityLevel) => activityLevel switch
        {
            ActivityLevel.LightlyActive => 1.375m,
            ActivityLevel.ModeratelyActive => 1.55m,
            ActivityLevel.VeryActive => 1.725m,
            ActivityLevel.ExtraActive => 1.9m,
            _ => 1.2m
        };

        private static decimal GoalFactor(Goal goal) => goal switch
        {
            Goal.LoseWeight => 0.8m,
            Goal.GainMuscle => 1.1m,
            _ => 1m
        };

        private static decimal ProteinPerKilogram(Goal goal) => goal switch
        {
            Goal.LoseWeight or Goal.GainMuscle => 2m,
            Goal.ImproveFitness => 1.8m,
            _ => 1.6m
        };
    }
}
