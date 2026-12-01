using TaFortin.Application.Common.Models;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Entities;
using TaFortin.Domain.ValueObjects;

namespace TaFortin.Application.Nutrition.Mappings
{
    /// <summary>Converte entidades de nutrição em DTOs, já com os nutrientes de cada porção calculados.</summary>
    public static class NutritionMappings
    {
        public static NutrientsDto ToDto(this Nutrients nutrients) => new()
        {
            Calories = Math.Round(nutrients.Calories, 1),
            Protein = Math.Round(nutrients.Protein, 1),
            Carbohydrates = Math.Round(nutrients.Carbohydrates, 1),
            Fat = Math.Round(nutrients.Fat, 1)
        };

        public static FoodDto ToDto(this Food food, int userId, IReadOnlyList<FoodServing>? servings = null) => new()
        {
            FoodId = food.FoodId,
            Name = food.Name,
            Source = food.Source,
            IsCustom = food.UserId is not null && food.UserId == userId,
            Calories = food.Calories,
            Protein = food.Protein,
            Carbohydrates = food.Carbohydrates,
            Fat = food.Fat,
            Servings = (servings ?? Array.Empty<FoodServing>())
                .OrderBy(serving => serving.Quantity)
                .Select(serving => new FoodServingDto
                {
                    FoodServingId = serving.FoodServingId,
                    Description = serving.Description,
                    Quantity = serving.Quantity
                })
                .ToList()
        };

        public static ExternalFoodDto ToDto(this OpenFoodFactsSearchHit hit) => new()
        {
            ExternalId = hit.Code,
            Name = hit.Name,
            Brand = hit.Brand
        };

        public static Nutrients NutrientsOf(MealItem item, IReadOnlyDictionary<int, Food> foods) =>
            foods.TryGetValue(item.FoodId, out var food) ? food.NutrientsFor(item.Quantity) : Nutrients.Zero;

        public static Nutrients NutrientsOf(FoodLog log, IReadOnlyDictionary<int, Food> foods) =>
            foods.TryGetValue(log.FoodId, out var food) ? food.NutrientsFor(log.Quantity) : Nutrients.Zero;

        public static MealItemDto ToDto(this MealItem item, IReadOnlyDictionary<int, Food> foods) => new()
        {
            MealItemId = item.MealItemId,
            FoodId = item.FoodId,
            FoodName = foods.TryGetValue(item.FoodId, out var food) ? food.Name : string.Empty,
            Quantity = item.Quantity,
            Nutrients = NutrientsOf(item, foods).ToDto()
        };

        public static FoodLogDto ToDto(this FoodLog log, IReadOnlyDictionary<int, Food> foods) => new()
        {
            FoodLogId = log.FoodLogId,
            FoodId = log.FoodId,
            FoodName = foods.TryGetValue(log.FoodId, out var food) ? food.Name : string.Empty,
            MealType = log.MealType,
            Quantity = log.Quantity,
            Date = log.Date,
            Nutrients = NutrientsOf(log, foods).ToDto()
        };

        public static MealPlanDto ToDto(
            this MealPlan mealPlan,
            IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals,
            IReadOnlyDictionary<int, Food> foods)
        {
            return new MealPlanDto
            {
                MealPlanId = mealPlan.MealPlanId,
                Name = mealPlan.Name,
                CalorieTarget = mealPlan.CalorieTarget,
                ProteinTarget = mealPlan.ProteinTarget,
                CarbohydrateTarget = mealPlan.CarbohydrateTarget,
                FatTarget = mealPlan.FatTarget,
                WaterTarget = mealPlan.WaterTarget,
                Meals = meals
                    .OrderBy(item => item.Meal.MealType)
                    .Select(item => new MealDto
                    {
                        MealId = item.Meal.MealId,
                        MealType = item.Meal.MealType,
                        Time = item.Meal.Time,
                        Items = item.Items.Select(mealItem => mealItem.ToDto(foods)).ToList(),
                        Nutrients = Nutrients.Sum(item.Items.Select(mealItem => NutrientsOf(mealItem, foods))).ToDto()
                    })
                    .ToList(),
                Nutrients = Nutrients
                    .Sum(meals.SelectMany(item => item.Items).Select(mealItem => NutrientsOf(mealItem, foods)))
                    .ToDto()
            };
        }

        public static WaterLogDto ToDto(this WaterLog waterLog) => new()
        {
            WaterLogId = waterLog.WaterLogId,
            Amount = waterLog.Amount,
            Date = waterLog.Date,
            CreatedDate = waterLog.CreatedDate
        };

        public static NutritionTargetsDto ToTargetsDto(this MealPlan mealPlan) => new()
        {
            CalorieTarget = mealPlan.CalorieTarget,
            ProteinTarget = mealPlan.ProteinTarget,
            CarbohydrateTarget = mealPlan.CarbohydrateTarget,
            FatTarget = mealPlan.FatTarget,
            WaterTarget = mealPlan.WaterTarget
        };
    }
}
