using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands
{
    public static class MealPlanCommandExtensions
    {
        /// <summary>Refeições e alimentos do comando como entidades, prontas para o repositório.</summary>
        public static IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> ToMeals(this IMealPlanCommand command)
        {
            return command.Meals
                .OrderBy(mealItem => mealItem.MealType)
                .Select(mealItem =>
                {
                    var meal = new Meal
                    {
                        MealType = mealItem.MealType,
                        Time = mealItem.Time
                    };

                    var items = mealItem.Items.Select(foodItem => new MealItem
                    {
                        FoodId = foodItem.FoodId,
                        Quantity = foodItem.Quantity
                    }).ToList();

                    return (Meal: meal, Items: (IReadOnlyList<MealItem>)items);
                })
                .ToList();
        }

        public static IEnumerable<int> FoodIds(this IMealPlanCommand command) =>
            command.Meals.SelectMany(meal => meal.Items).Select(item => item.FoodId).Distinct();
    }
}
