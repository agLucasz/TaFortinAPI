using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;
using TaFortin.Shared.Extensions;

namespace TaFortin.Application.Nutrition.Commands
{
    public static class FoodCommandExtensions
    {
        /// <summary>Alimento do usuário a partir do comando (valores por 100 g).</summary>
        public static Food ToFood(this IFoodCommand command, int foodId = 0)
        {
            var name = command.Name.Trim();

            return new Food
            {
                FoodId = foodId,
                Name = name,
                SearchName = name.NormalizeForComparison(),
                Source = FoodSource.User,
                UserId = command.UserId,
                Calories = command.Calories,
                Protein = command.Protein,
                Carbohydrates = command.Carbohydrates,
                Fat = command.Fat
            };
        }

        public static IReadOnlyList<FoodServing> ToServings(this IFoodCommand command) =>
            command.Servings
                .Select(serving => new FoodServing
                {
                    Description = serving.Description.Trim(),
                    Quantity = serving.Quantity
                })
                .ToList();
    }
}
