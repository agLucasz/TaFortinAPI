using System.Globalization;
using FluentValidation.Results;
using MediatR;
using TaFortin.Application.AiCoach.DTOs;
using TaFortin.Application.AiCoach.Interfaces;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Application.Nutrition.Services;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;
using ValidationException = TaFortin.Application.Common.Exceptions.ValidationException;

namespace TaFortin.Application.AiCoach.Commands.GenerateMealPlan
{
    public class GenerateMealPlanCommandHandler : IRequestHandler<GenerateMealPlanCommand, MealPlanDto>
    {
        /// <summary>Alimentos enviados ao gerador (catálogo público + os do usuário).</summary>
        public const int MaximumCatalogSize = 300;

        private const decimal MinimumQuantity = 5m;
        private const decimal MaximumQuantity = 1500m;
        private const int MaximumItemsPerMeal = 8;
        private const string DefaultName = "Plano sugerido pela IA";

        private readonly IMealPlanGenerator _generator;
        private readonly IFoodRepository _foodRepository;
        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IUserProfileRepository _userProfileRepository;

        public GenerateMealPlanCommandHandler(
            IMealPlanGenerator generator,
            IFoodRepository foodRepository,
            IMealPlanRepository mealPlanRepository,
            IUserProfileRepository userProfileRepository)
        {
            _generator = generator;
            _foodRepository = foodRepository;
            _mealPlanRepository = mealPlanRepository;
            _userProfileRepository = userProfileRepository;
        }

        public async Task<MealPlanDto> Handle(GenerateMealPlanCommand request, CancellationToken cancellationToken)
        {
            var profile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            var targets = await ResolveTargetsAsync(request, profile, cancellationToken);

            var mealTypes = (request.MealTypes.Count == 0 ? GenerateMealPlanCommand.DefaultMealTypes : request.MealTypes)
                .Distinct()
                .OrderBy(mealType => mealType)
                .ToList();

            var foods = await _foodRepository.SearchAsync(request.UserId, null, false, MaximumCatalogSize, cancellationToken);
            var servings = await _foodRepository.GetServingsAsync(foods.Select(food => food.FoodId), cancellationToken);
            var catalog = foods.ToDictionary(food => food.FoodId);

            var generated = await _generator.GenerateAsync(new MealPlanGenerationRequest
            {
                CalorieTarget = targets.CalorieTarget,
                ProteinTarget = targets.ProteinTarget,
                CarbohydrateTarget = targets.CarbohydrateTarget,
                FatTarget = targets.FatTarget,
                ProfileSummary = profile is null ? null : DescribeProfile(profile),
                Preferences = string.IsNullOrWhiteSpace(request.Preferences) ? null : request.Preferences.Trim(),
                MealTypes = mealTypes,
                Foods = foods.Select(food => new MealPlanGenerationFood
                {
                    FoodId = food.FoodId,
                    Name = food.Name,
                    Calories = food.Calories,
                    Protein = food.Protein,
                    Carbohydrates = food.Carbohydrates,
                    Fat = food.Fat,
                    Servings = servings.TryGetValue(food.FoodId, out var foodServings)
                        ? string.Join("; ", foodServings.Select(serving =>
                            $"{serving.Description} = {serving.Quantity.ToString("0.##", CultureInfo.InvariantCulture)} g"))
                        : null
                }).ToList()
            }, cancellationToken);

            var meals = Sanitize(generated, mealTypes, catalog);

            if (meals.Count == 0)
            {
                throw new ExternalServiceException("IA");
            }

            var mealPlan = new MealPlan
            {
                UserId = request.UserId,
                Name = string.IsNullOrWhiteSpace(generated.Name) ? DefaultName : Truncate(generated.Name.Trim(), 150),
                CalorieTarget = targets.CalorieTarget,
                ProteinTarget = targets.ProteinTarget,
                CarbohydrateTarget = targets.CarbohydrateTarget,
                FatTarget = targets.FatTarget,
                WaterTarget = targets.WaterTarget
            };

            return mealPlan.ToDto(meals, catalog);
        }

        /// <summary>
        /// Confere a resposta do gerador: só alimentos do catálogo, só as refeições pedidas (uma de
        /// cada), porções entre 5 g e 1,5 kg arredondadas de 5 em 5 g e alimentos repetidos somados.
        /// </summary>
        public static IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> Sanitize(
            GeneratedMealPlan generated,
            IReadOnlyCollection<MealType> mealTypes,
            IReadOnlyDictionary<int, Food> catalog)
        {
            return generated.Meals
                .Where(meal => mealTypes.Contains(meal.MealType))
                .GroupBy(meal => meal.MealType)
                .Select(group => group.First())
                .OrderBy(meal => meal.MealType)
                .Select(meal =>
                {
                    var items = meal.Items
                        .Where(item => catalog.ContainsKey(item.FoodId))
                        .GroupBy(item => item.FoodId)
                        .Select(group => new MealItem
                        {
                            FoodId = group.Key,
                            Quantity = RoundQuantity(group.Sum(item => item.Quantity))
                        })
                        .Where(item => item.Quantity >= MinimumQuantity)
                        .Take(MaximumItemsPerMeal)
                        .ToList();

                    return (Meal: new Meal { MealType = meal.MealType, Time = meal.Time }, Items: (IReadOnlyList<MealItem>)items);
                })
                .Where(meal => meal.Items.Count > 0)
                .ToList();
        }

        private async Task<NutritionTargetsDto> ResolveTargetsAsync(
            GenerateMealPlanCommand request,
            UserProfile? profile,
            CancellationToken cancellationToken)
        {
            var plan = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);
            var current = NutritionTargetsCalculator.Resolve(plan?.MealPlan, profile, DateOnly.FromDateTime(DateTime.UtcNow));

            if (request.CalorieTarget is null && current is null)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(
                        nameof(request.CalorieTarget),
                        "Informe as metas ou complete seu perfil para a IA calcular o plano.")
                });
            }

            return new NutritionTargetsDto
            {
                CalorieTarget = request.CalorieTarget ?? current!.CalorieTarget,
                ProteinTarget = request.ProteinTarget ?? current?.ProteinTarget ?? 0,
                CarbohydrateTarget = request.CarbohydrateTarget ?? current?.CarbohydrateTarget ?? 0,
                FatTarget = request.FatTarget ?? current?.FatTarget ?? 0,
                WaterTarget = current?.WaterTarget
            };
        }

        private static string DescribeProfile(UserProfile profile)
        {
            var goal = profile.Goal switch
            {
                Goal.LoseWeight => "perder peso",
                Goal.GainMuscle => "ganhar massa muscular",
                Goal.ImproveFitness => "melhorar o condicionamento",
                _ => "manter o peso"
            };

            var activity = profile.ActivityLevel switch
            {
                ActivityLevel.LightlyActive => "levemente ativo",
                ActivityLevel.ModeratelyActive => "moderadamente ativo",
                ActivityLevel.VeryActive => "muito ativo",
                ActivityLevel.ExtraActive => "extremamente ativo",
                _ => "sedentário"
            };

            return $"Objetivo: {goal}. Nível de atividade: {activity}. Peso: {profile.CurrentWeight} kg. Altura: {profile.Height} cm.";
        }

        private static decimal RoundQuantity(decimal quantity) =>
            Math.Clamp(Math.Round(quantity / 5m, MidpointRounding.AwayFromZero) * 5m, 0, MaximumQuantity);

        private static string Truncate(string value, int length) => value.Length <= length ? value : value[..length].TrimEnd();
    }
}
