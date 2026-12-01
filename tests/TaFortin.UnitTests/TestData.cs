using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.UnitTests
{
    /// <summary>Entidades usadas por vários testes.</summary>
    internal static class TestData
    {
        public const int UserId = 1;

        public static UserProfile Profile(Gender gender = Gender.Male, Goal goal = Goal.GainMuscle) => new()
        {
            UserId = UserId,
            BirthDate = new DateTime(1995, 4, 12),
            Height = 178,
            CurrentWeight = 80,
            Gender = gender,
            ActivityLevel = ActivityLevel.ModeratelyActive,
            Goal = goal
        };

        public static Food Food(int id, string name, decimal calories, decimal protein, decimal carbohydrates, decimal fat, int? userId = null, bool active = true) => new()
        {
            FoodId = id,
            Name = name,
            Calories = calories,
            Protein = protein,
            Carbohydrates = carbohydrates,
            Fat = fat,
            UserId = userId,
            Source = userId is null ? FoodSource.Catalog : FoodSource.User,
            Active = active
        };

        public static readonly Food Arroz = Food(1, "Arroz branco cozido", 128m, 2.5m, 28.1m, 0.2m);
        public static readonly Food PaoFrances = Food(8, "Pão francês", 300m, 8m, 58.6m, 3.1m);
        public static readonly Food Frango = Food(18, "Peito de frango grelhado", 159m, 32m, 0m, 2.5m);
        public static readonly Food Ovo = Food(26, "Ovo de galinha cozido", 146m, 13.3m, 0.6m, 9.5m);

        public static IReadOnlyDictionary<int, Food> Catalog(params Food[] foods) => foods.ToDictionary(food => food.FoodId);
    }
}
