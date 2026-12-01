using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;

namespace TaFortin.Application.Nutrition.Validators
{
    public abstract class MealPlanCommandValidatorBase<T> : AbstractValidator<T> where T : IMealPlanCommand
    {
        public const int MaximumMeals = 6;

        private readonly IFoodRepository _foodRepository;

        protected MealPlanCommandValidatorBase(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome do plano alimentar é obrigatório.")
                .MaximumLength(150)
                .WithMessage("O nome do plano alimentar deve ter no máximo 150 caracteres.");

            RuleFor(x => x.CalorieTarget)
                .InclusiveBetween(800, 10000)
                .WithMessage("A meta de calorias deve estar entre 800 e 10000 kcal.");

            RuleFor(x => x.ProteinTarget)
                .InclusiveBetween(0, 1000)
                .WithMessage("A meta de proteína deve estar entre 0 e 1000 g.");

            RuleFor(x => x.CarbohydrateTarget)
                .InclusiveBetween(0, 2000)
                .WithMessage("A meta de carboidratos deve estar entre 0 e 2000 g.");

            RuleFor(x => x.FatTarget)
                .InclusiveBetween(0, 1000)
                .WithMessage("A meta de gorduras deve estar entre 0 e 1000 g.");

            RuleFor(x => x.WaterTarget)
                .InclusiveBetween(500, 10000)
                .When(x => x.WaterTarget is not null)
                .WithMessage("A meta de água deve estar entre 500 e 10000 ml.");

            RuleFor(x => x.Meals)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O plano alimentar deve ter ao menos uma refeição.")
                .Must(meals => meals.Count <= MaximumMeals)
                .WithMessage($"O plano alimentar pode ter no máximo {MaximumMeals} refeições.")
                .Must(meals => meals.Select(meal => meal.MealType).Distinct().Count() == meals.Count)
                .WithMessage("Cada refeição pode aparecer apenas uma vez no plano alimentar.")
                .MustAsync(HaveExistingFoods)
                .WithMessage("Um ou mais alimentos informados não existem no catálogo.");

            RuleForEach(x => x.Meals).SetValidator(new CreateMealPlanMealItemCommandValidator());
        }

        private async Task<bool> HaveExistingFoods(T command, List<CreateMealPlanMealItemCommand> meals, CancellationToken cancellationToken)
        {
            var foodIds = command.FoodIds().Where(id => id > 0).ToList();
            if (foodIds.Count == 0)
            {
                return true;
            }

            var foods = await _foodRepository.GetByIdsAsync(foodIds, cancellationToken);
            return foodIds.All(id => foods.TryGetValue(id, out var food) && food.IsAvailableTo(command.UserId));
        }
    }
}
